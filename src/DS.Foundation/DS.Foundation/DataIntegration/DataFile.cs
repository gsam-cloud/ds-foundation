using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.DataIntegration
{
    public class DataFile
    {
        public string Name
        {
            get
            {
                return this.FileName.Split('.')[0];
            }
        }
        public string FileName { get; private set; }
        public string ContentType { get; private set; }
        public int ContentLength { get; private set; }

        private string _content = null;
        public string Content
        {
            get
            {
                if (_content == null)
                {
                    using (var steam = new System.IO.MemoryStream())
                    {
                        this.DataStream.Seek(0, SeekOrigin.Begin);
                        this.DataStream.CopyTo(steam);
                        steam.Seek(0, SeekOrigin.Begin);
                        _content = new StreamReader(steam).ReadToEnd();
                    }
                }
                return _content;
            }
        }
        public Stream DataStream { get; private set; } = null;

        public DataFile(string filename, string contentType)
        {
            this.FileName = filename;
            this.ContentType = contentType;
            this.DataStream = null;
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

            _content = null;
        }

        public void CopyTo(Stream stream)
        {
            this.DataStream.Seek(0, SeekOrigin.Begin);
            this.DataStream.CopyTo(stream);
            this.DataStream.Seek(0, SeekOrigin.Begin);
            stream.Seek(0, SeekOrigin.Begin);
        }
    }
}
