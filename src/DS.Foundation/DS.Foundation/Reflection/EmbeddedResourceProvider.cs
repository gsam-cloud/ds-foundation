using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Reflection
{
    public class EmbeddedResourceProvider
    {
        private System.Reflection.Assembly assembly;

        public EmbeddedResourceProvider(System.Reflection.Assembly assembly)
        {
            this.assembly = assembly;
        }

        public string GetEmbeddedResourceAsString(string endsWith)
        {
            string resourceName = assembly.GetManifestResourceNames().Single(str => str.EndsWith(endsWith));

            using (System.IO.Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                using (System.IO.StreamReader reader = new System.IO.StreamReader(stream, true))
                {
                    var enc = reader.CurrentEncoding;
                    string content = reader.ReadToEnd();
                    return content;
                }
            }
        }

        public System.IO.Stream GetEmbeddedResourceAsStream(string endsWith)
        {
            string resourceName = assembly.GetManifestResourceNames().Single(str => str.EndsWith(endsWith));

            return assembly.GetManifestResourceStream(resourceName);
        }

        public System.Xml.XmlDocument GetEmbeddedResourceAsXmlDocument(string endsWith)
        {
            string resourceName = assembly.GetManifestResourceNames().Single(str => str.EndsWith(endsWith));

            var stream = assembly.GetManifestResourceStream(resourceName);
            var xmlDocument = new System.Xml.XmlDocument();
            xmlDocument.Load(stream);
            return xmlDocument;
        }
    }
}
