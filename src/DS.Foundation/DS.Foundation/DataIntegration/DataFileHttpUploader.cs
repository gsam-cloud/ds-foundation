using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.DataIntegration
{
    public class DataFileHttpUploader(string userAgent = "DataFileHttpUploader")
    {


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
                    dataFile.FileName,
                    dataFile.FileName,
                    dataFile.ContentType,
                    url);
                return content;
            }
        }
    }
}
