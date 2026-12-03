using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace Guumbo.Controls
{
    public class FileDialogButton<T>
        : IconButton
        where T : FileDialog
    {
        public event CancelEventHandler FileOK;

        public static readonly DependencyProperty FileNameProperty
            = DependencyProperty.Register("FileName",
                typeof(string),
                typeof(FileDialogButton<T>));

        public static readonly DependencyProperty InitialDirectoryProperty
            = DependencyProperty.Register("InitialDirectory",
                typeof(string),
                typeof(FileDialogButton<T>));

        public string FileName
        {
            get => Dialog.FileName;
            set
            {
                Dialog.FileName = value;
                InitialDirectory = File.DirectoryName;
            }
        }

        public string InitialDirectory
        {
            get => Dialog.InitialDirectory;
            set => Dialog.InitialDirectory = value;
        }

        public FileInfo File
        {
            get => new FileInfo(Dialog.FileName);
        }

        public string Filter
        {
            get => Dialog.Filter;
            set => Dialog.Filter = value;
        }

        public string DefaultExt
        {
            get => Dialog.DefaultExt;
            set => Dialog.DefaultExt = value;
        }

        public string Title
        {
            get => Dialog.Title;
            set => Dialog.Title = value;
        }

        Dictionary<Type, DialogIcon> DialogIcons = new Dictionary<Type, DialogIcon>
        {
            {typeof(FileDialogButtonOpen),new DialogIcon(Guumbo.Controls.Properties.Resources.Open,"Open")},
            {typeof(FileDialogButtonSave),new DialogIcon(Guumbo.Controls.Properties.Resources.Save,"Save")},
            {typeof(FileDialogButtonNew),new DialogIcon(Guumbo.Controls.Properties.Resources.Create,"New")},
        };

        private T _Dialog { get; set; }
        public T Dialog
        {
            get => _Dialog;
            set
            {
                _Dialog = value;
                Type t = this.GetType();
                Icon = DialogIcons[t].Icon;
                Title = DialogIcons[t].Title;
                _Dialog.FileOk += Dialog_FileOk;
            }
        }

        public FileDialogButton(T Dialog)
        {
            this.Dialog = Dialog;
            Dialog.FileOk += Dialog_FileOk;
            Click += FileDialogButton_Click;
        }

        private void FileDialogButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Dialog.ShowDialog();
        }

        private void Dialog_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            FileOK?.Invoke(sender, e);
        }
    }
}
