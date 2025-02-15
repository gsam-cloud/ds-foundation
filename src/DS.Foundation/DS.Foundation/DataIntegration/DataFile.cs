using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.DataIntegration
{
    public class DataFile
    {
        public string FileName { get; private set; }
        public string ContentType { get; private set; } //mime-types: "text/html"
        public int ContentLength { get; private set; }

        public string Content { get { return this.ToString(); } }

        public Stream DataStream { get; private set; } = null!;
        public DataFile(string filename, string contentType)
        {
            this.FileName = filename;
            this.ContentType = contentType;
            this.DataStream = null!;
            this.ContentLength = 0;
        }

        public DataFile(string filename, string contentType, Stream stream)
        {
            this.FileName = filename;
            this.ContentType = contentType;
            this.SetDataStream(stream);
        }

        public void SetDataStream(Stream stream)
        {
            this.ContentLength = System.Convert.ToInt32(stream.Length);
            stream.Seek(0, SeekOrigin.Begin);

            var dataStream = new MemoryStream();
            stream.CopyTo(dataStream);

            dataStream.Seek(0, SeekOrigin.Begin);
            this.DataStream = dataStream;
        }

        public override string ToString()
        {
            var steam = new System.IO.MemoryStream();
            this.DataStream.Seek(0, SeekOrigin.Begin);
            this.DataStream.CopyTo(steam);
            steam.Seek(0, SeekOrigin.Begin);
            return new StreamReader(steam).ReadToEnd();
        }

    }
}
