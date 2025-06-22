using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.DataIntegration
{
    public class DataFileHttpUploader
    {
        string userAgent;
        public DataFileHttpUploader(string userAgent = "HttpUploader")
        {
            this.userAgent = userAgent;
        }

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
        private string UploadMultipart(
            byte[] file, 
            string name, 
            string filename, 
            string contentType, 
            string url)
        {
            var ticks = DateTime.Now.Ticks;
            var boundary = "-----" + ticks.ToString("x");

            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
            requestMessage.Headers.ExpectContinue = false;

            var multiPartContent = new MultipartFormDataContent(boundary);
            var byteArrayContent = new ByteArrayContent(file);
            byteArrayContent.Headers.Add("Content-Type", contentType);
            multiPartContent.Add(byteArrayContent, name, filename);
            requestMessage.Content = multiPartContent;

            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);
            try
            {
                var httpRequest = httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseContentRead, CancellationToken.None);
                var httpResponse = httpRequest.Result;
                var statusCode = httpResponse.StatusCode;
                var responseContent = httpResponse.Content;

                if (responseContent != null)
                {
                    var stringContentsTask = responseContent.ReadAsStringAsync();
                    var stringContents = stringContentsTask.Result;
                    return stringContents;
                }
                return "";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return "";
            }
        }

        public string Send(
            DataFile dataFile, 
            string url)
        {
            using (var ms = new MemoryStream())
            {
                dataFile.CopyTo(ms);
                var content = UploadMultipart(
                    ms.ToArray(),
                    dataFile.Name,
                    dataFile.FileName,
                    dataFile.ContentType,
                    url);
                return content;
            }
        }

        public string SaveToTemp(DataFile file)
        {
            var tempDir = Path.GetTempPath();
            string fullname = Path.Combine(tempDir, file.FileName);
            using (FileStream outputFileStream = new FileStream(fullname, FileMode.Create))
            {
                file.CopyTo(outputFileStream);
            }
            return fullname;
        }

    }
}
