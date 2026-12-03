using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public class FileDialogButtonNew
        : FileDialogButton<SaveFileDialog>
    {
        public FileDialogButtonNew()
            : base(new SaveFileDialog() { CheckFileExists = false })
        {
            Title = "New";
            Dialog = new SaveFileDialog();
        }
    }
}
