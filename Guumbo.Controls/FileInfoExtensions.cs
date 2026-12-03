using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public static class FileInfoExtensions
    {
        public static FileInfo ToFile(this string path)
        {
            FileInfo retval = new FileInfo(path);
            return retval;
        }
        public static string ReadAllText(this FileInfo file)
        {
            string retval = File.ReadAllText(file.FullName);
            return retval;
        }
    }
}
