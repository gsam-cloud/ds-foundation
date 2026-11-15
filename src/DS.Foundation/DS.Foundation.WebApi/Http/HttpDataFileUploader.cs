using DS.Foundation.DataIntegration;
using DS.Foundation.WebApi.Logger;
using DS.Foundation.WebApi.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Http
{
    public class HttpDataFileUploader
    {
        private static readonly HttpClient SharedHttpClient = new HttpClient();

        DataLaneContext context;
        IWebApiLogger logger;
        string userAgent;
        public HttpDataFileUploader(DataLaneContext context, IWebApiLogger logger, string userAgent = "HttpUploader")
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.userAgent = userAgent ?? throw new ArgumentNullException(nameof(userAgent));
        }
        [Obsolete("Use SendAsync.")]
        public WebApiLogEvent Send(
            DataFile dataFile,
            string url)
        {
            return SendAsync(dataFile, url, CancellationToken.None).ConfigureAwait(false).GetAwaiter().GetResult();
        }

        public async Task<WebApiLogEvent> SendAsync(
            DataFile dataFile,
            string url,
            CancellationToken cancellationToken = default)
        {
            using (var ms = new MemoryStream())
            {
                dataFile.CopyTo(ms);
                return await UploadMultipartAsync(
                    ms.ToArray(),
                    dataFile.Name,
                    dataFile.FileName,
                    dataFile.ContentType,
                    url,
                    cancellationToken).ConfigureAwait(false);
            }
        }

        private void CreateFolder(string folder)
        {
            if (System.IO.Directory.Exists(folder) == false)
            {
                System.IO.Directory.CreateDirectory(folder);
            }
        }
        public string SaveToTemp(DataFile file, string tempFolder = "")
        {
            if (string.IsNullOrEmpty(tempFolder))
            {
                tempFolder = Path.GetTempPath();
            }
            CreateFolder(tempFolder);
            string fullname = Path.Combine(tempFolder, file.FileName);
            using (FileStream outputFileStream = new FileStream(fullname, FileMode.Create))
            {
                file.CopyTo(outputFileStream);
            }
            return fullname;
        }

        private async Task<WebApiLogEvent> UploadMultipartAsync(
            byte[] file,
            string name,
            string filename,
            string contentType,
            string url,
            CancellationToken cancellationToken)
        {
            var ticks = DateTime.Now.Ticks;
            var boundary = "-----" + ticks.ToString("x");

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Headers.ExpectContinue = false;
            if (!string.IsNullOrEmpty(userAgent))
            {
                httpRequest.Headers.TryAddWithoutValidation("User-Agent", userAgent);
            }

            var multiPartContent = new MultipartFormDataContent(boundary);
            var byteArrayContent = new ByteArrayContent(file);
            byteArrayContent.Headers.Add("Content-Type", contentType);
            multiPartContent.Add(byteArrayContent, name, filename);
            httpRequest.Content = multiPartContent;

            var evento = new WebApiLogEvent();
            try
            {
                evento.BaseUrl = url;
                evento.TenantCode =
                    context.Parameters.ContainsKey("TENANT-CODE") ?
                    context.Parameters["TENANT-CODE"] : "";
                evento.EndPoint = url.Split('/').Last();
                evento.HttpRequestMethod = httpRequest.Method.ToString();
                evento.HttpRequestHeader = httpRequest.Headers.ToString();
                if (httpRequest.Content != null)
                {
                    evento.HttpRequestBody = await httpRequest.Content.ReadAsStringAsync().ConfigureAwait(false);
                }

                var httpResponse = await SharedHttpClient
                    .SendAsync(httpRequest, HttpCompletionOption.ResponseContentRead, cancellationToken)
                    .ConfigureAwait(false);

                var content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                evento.HttpResponseBody = content;
                evento.HttpResponseHeader = httpResponse.Headers.ToString();
                evento.HttpResponseStatusCode = (int)httpResponse.StatusCode;
                evento.HttpResponseStatusDescription = httpResponse.StatusCode.ToString();
                logger.Information(evento);
            }
            catch (Exception ex)
            {
                logger.Error(evento, ex);
            }
            return evento;
        }

        [Obsolete]
        public string UploadMultipartRaw(byte[] file, string name, string filename, string contentType, string url)
        {
            var webClient = new WebClient();
            string boundary = "------------------------" + DateTime.Now.Ticks.ToString("x");
            webClient.Headers.Add("Content-Type", "multipart/form-data; boundary=" + boundary);
            webClient.Headers.Add("User-Agent", userAgent);

            var fileData = webClient.Encoding.GetString(file);
            var package = string.Format("--{0}\r\nContent-Disposition: form-data; name=\"{1}\"; filename=\"{2}\"\r\nContent-Type: {3}\r\n\r\n{4}\r\n--{0}--\r\n", boundary, name, filename, contentType, fileData);

            var nfile = webClient.Encoding.GetBytes(package);

            var resp = webClient.UploadData(url, "POST", nfile);
            var str = System.Text.Encoding.Default.GetString(resp);
            return str;
        }
    }
}
