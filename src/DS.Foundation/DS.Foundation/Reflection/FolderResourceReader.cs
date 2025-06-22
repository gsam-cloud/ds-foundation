using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Reflection
{
    public class FolderResourceReader
    {
        public FolderResourceReader()
        {
        }

        public static Stream GetStream(string resourceRelativePath)
        {
            var resourceFullPath = Path.Combine(Environment.CurrentDirectory, resourceRelativePath);
            var fileStream = new FileStream(resourceFullPath, FileMode.Open);
            return fileStream;
        }
    }
}
