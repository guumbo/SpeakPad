using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public class FileDialogButtonSave
        : FileDialogButton<SaveFileDialog>
    {
        public FileDialogButtonSave()
            : base(new SaveFileDialog() { CheckFileExists = true })
        {
            Title = "Save";
            Dialog = new SaveFileDialog();
        }
    }
}
