using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Log
{
    public class WebApiMessage
    {
        public string Layer { get; set; }
        public string Message { get; set; }
        public string Level { get; set; }
        public string Endpoint { get; set; }
        public int Line { get; set; }
        public string Class { get; set; }
        public WebApiMessage(Exception ex)
        {
            if (ex == null) return;
            System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(ex, true);
            Class = trace.GetFrame(0).GetMethod().ReflectedType.Name;
            Line = trace.GetFrame(0).GetFileLineNumber();
            Message = ex.Message;
        }
        public string GetAdminMessage()
        {
            return $"[{Class}] [LINE {Line}] [{Layer.ToUpperInvariant()}] [{Endpoint}] [{Level.ToUpperInvariant()}] {Message}";
        }
        public string GetUserMessage()
        {
            return $"[{Endpoint}] [{Level.ToUpperInvariant()}] {Message}";
        }
    }
}
