using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Guumbo.Controls
{
    public static class WindowExtensions
    {
        public static T FindAs<T>(this Window window, params string[] names)
            where T : DependencyObject
        {
            T retval = null;
            foreach(string name in names)
            {
                retval = window.FindName(name) as T;
                if (retval != null)
                    return retval;
            }
            return retval;
        }
        public static TreeView Tree(this Window window)
        {
            return window.FindAs<TreeView>("Tree");
        }
        public static TabItem tabGrid(this Window window)
        {
            return window.FindAs<TabItem>("tabGrid");
        }
        public static TabItem tabMessages(this Window window)
        {
            return window.FindAs<TabItem>("tabMessages");
        }
        public static TextBox txtMessages(this Window window)
        {
            return window.FindAs<TextBox>("txtMessages");
        }
        public static TextBlock Status(this Window window)
        {
            return window.FindAs<TextBlock>("Status");
        }
        public static ProgressBar Progress(this Window window)
        {
            return window.FindAs<ProgressBar>("Progress");
        }
        public static Task ProcessTask(this Window window, Action act, Action<Exception> fin = null)
        {
            Task retval = new Task(
                () =>
                {
                    window.Process(act, fin);
                }
            );
            retval.Start();
            return retval;
        }
        public static Thread ProcessThread(this Window window, Action act, Action<Exception> fin = null)
        {
            Thread retval = new Thread(
                () =>
                {
                    window.Process(act, fin);
                }
                )
            {
                IsBackground = true
            };
            retval.Start();
            return retval;
        }
        public static Exception Process(this Window window, Action act, Action<Exception> fin = null)
        {
            TextBlock Status = window.Status();
            Exception retval = null;
            try
            {
                window.Dispatcher.Invoke(() => {
                    Mouse.OverrideCursor = Cursors.Wait;
                    Status.Update("Working.");
                    act.Invoke();
                    Status.Update($"Complete.{DateTime.Now}");
                    fin?.Invoke(retval);
                });
            }
            catch(Exception ex)
            {
                retval = ex;
                window.Dispatcher.Invoke(() =>
                {
                    window.DisplayException(ex);
                });
                return ex;
            }
            finally
            {
                window.Dispatcher.Invoke(() =>
                {
                    Mouse.OverrideCursor = null;
                });
            }
            return retval;
        }
        public static void DisplayException(this Window window, Exception ex, bool clear = true)
        {
            window.Dispatcher.Invoke(() => {
                TabItem tabMessages = window.tabMessages();
                TextBox txtMessages = window.txtMessages();

                if (clear)
                    txtMessages.Clear();
                txtMessages.AppendText($"{ex.Message}\r\n\r\n{ex.StackTrace}\r\n\r\n\r\n\r\n\r\n\r\n");
                if (ex.InnerException != null)
                    window.DisplayException(ex.InnerException, false);
            });
        }
        public static T ShowIt<T>(this Window owner, bool modeless = true)
            where T:Window,new()
        {
            T retval = new T
            {
                Owner = owner
            };
            if (modeless)
                retval.Show();
            else
                retval.ShowDialog();
            return retval;
        }
    }
}
