using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public class FileDialogButtonOpen
        : FileDialogButton<OpenFileDialog>
    {
        public FileDialogButtonOpen()
            : base(new OpenFileDialog() { CheckFileExists = true })
        {
            Title = "Open";
            Dialog = new OpenFileDialog();
        }
    }
}
