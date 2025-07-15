using DS.Foundation.Services.Extensions;
using DS.Foundation.WebApi.Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Logger
{
    public class FileSystemWebApiLogger : IWebApiLogger, IApplicationService
    {
        protected readonly string _rootPath = Path.GetTempPath();

        public FileSystemWebApiLogger(IConfiguration configuration)
        {
            var basePath = configuration.GetValue<string>("System:Logs:BasePath");

            if (!string.IsNullOrEmpty(basePath))
            {
                _rootPath = Path.Combine(basePath, "WebApi");
            }
            else
            {
                _rootPath = Path.Combine(Path.GetTempPath(), "WebApi");
            }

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
            var datetime = evento.Timestamp.ToString("yyyyMMdd-HHmmss");
            var ticks = DateTime.Now.Ticks.ToString();
            var filename = $"{datetime}_{ticks}.json";
            CreateFile(folder, filename, evento);
        }

        public void Information(WebApiLogEvent evento)
        {
            var folder = DetermineFolderPath(evento);
            var datetime = evento.Timestamp.ToString("yyyyMMdd-HHmmss");
            var ticks = DateTime.Now.Ticks.ToString();
            var filename = $"{datetime}_{ticks}.json";
            CreateFile(folder, filename, evento);
        }
    }
}
