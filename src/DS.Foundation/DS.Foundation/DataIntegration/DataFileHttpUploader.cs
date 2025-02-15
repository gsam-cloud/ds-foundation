using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.DataIntegration
{
    public class DataFileHttpUploader
    {
        private string UploadMultipartToAxumMain(
            byte[] file, 
            string name, 
            string filename, 
            string contentType, 
            string url,
            string userAgent = "DataFileHttpUploader")
        {
            var http = new HttpClient();
            var ticks = DateTime.Now.Ticks;
            var boundary = "-----" + ticks.ToString("x");
           
            http.DefaultRequestHeaders.Add("Content-Type", "multipart/form-data; boundary=" + boundary);
            http.DefaultRequestHeaders.Add("User-Agent", userAgent);

            var fileData = Encoding.Default.GetString(file);
            var package = string.Format("--{0}\r\nContent-Disposition: form-data; name=\"{1}\"; filename=\"{2}\"\r\nContent-Type: {3}\r\n\r\n{4}\r\n--{0}--\r\n", boundary, name, filename, contentType, fileData);

            var nfile = Encoding.Default.GetBytes(package);

            var request = new HttpRequestMessage();
            request.Method = HttpMethod.Post;
            request.RequestUri = new Uri(url);
            var response = http.Send(request);

            var content = Encoding.Default.GetString(response.Content.ReadAsByteArrayAsync().Result);
            return content;
        }
    }
}
