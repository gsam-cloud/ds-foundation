using DS.Foundation.Services.Extensions;
using DS.Foundation.WebApi.Logging;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DS.Foundation.WebApi.Logger
{
    public class FileSystemWebApiLogger : IWebApiLogger
    {
        protected readonly string _rootPath;

        public FileSystemWebApiLogger(string basePath)
        {
            _rootPath = basePath;
            CreateFolder(_rootPath);
        }

        private void CreateFolder(string folder)
        {
            if (System.IO.Directory.Exists(folder) == false)
            {
                System.IO.Directory.CreateDirectory(folder);
            }
        }

        private void CreateFile(string folder, string filename, WebApiLogEvent evento)
        {
            CreateFolder(folder);
            var filepath = Path.Combine(folder, filename);
            string jsonString = JsonSerializer.Serialize(evento);
            File.WriteAllText(filepath, jsonString);
        }

        private string DetermineFolderPath(WebApiLogEvent evento)
        {
            var endpoint = evento.EndPoint.Split('/').Last().Split('.').First().Split('?').First();
            var date = evento.Timestamp.ToString("yyyy_MM_dd");
            var folder = Path.Combine(_rootPath, evento.TenantCode, date, endpoint);
            return folder;
        }

        public void Error(WebApiLogEvent evento, Exception exception)
        {
            var folder = DetermineFolderPath(evento);
            var ticks = DateTime.Now.Ticks.ToString();
            var guid = Guid.NewGuid().ToString("N").ToUpperInvariant();
            var filename = $"{ticks}_{guid}.json";
            CreateFile(folder, filename, evento);
        }

        public void Information(WebApiLogEvent evento)
        {
            var folder = DetermineFolderPath(evento);
            var ticks = DateTime.Now.Ticks.ToString();
            var guid = Guid.NewGuid().ToString("N").ToUpperInvariant();
            var filename = $"{ticks}_{guid}.json";
            CreateFile(folder, filename, evento);
        }
    }
}
