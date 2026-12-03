using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public static class ControlExtensions
    {
        public static void Update(this TextBlock control, string message)
        {
            control.Dispatcher.Invoke(() => {
                control.Text = message;
            });
        }
        public static void Update(this TextBox control, string message)
        {
            control.Dispatcher.Invoke(() => {
                control.Text = message;
            });
        }
        public static void Update(this ProgressBar control, int value, int? max = null)
        {
            control.Dispatcher.Invoke(() => {
                control.Maximum = (max != null) ? value : control.Maximum;
                control.Value = value;
            });
        }
        public static T GetParent<T>(this FrameworkElement curr)
            where T : FrameworkElement
        {
            if (curr is T)
                return curr as T;
            else
                return (curr.Parent as FrameworkElement).GetParent<T>();
        }
        public static GridLength ToLength(this GridUnitType type, double length = 100)
        {
            GridLength retval = new GridLength(length, type);
            return retval;
        }

        public static RowDefinition ToRowDefinition(this GridUnitType type, double length = 100)
        {
            GridLength glength = new GridLength(length, type);
            RowDefinition retval = new RowDefinition() { Height = glength };
            return retval;
        }

        public static ColumnDefinition ToColumnDefinition(this GridUnitType type, double length = 100)
        {
            GridLength glength = new GridLength(length, type);
            ColumnDefinition retval = new ColumnDefinition() { Width = glength };
            return retval;
        }
        public static W GetWindow<W>(this FrameworkElement ele)
            where W : Window
        {
            return Window.GetWindow(ele) as W;
        }
        public static Window GetWindow(this FrameworkElement ele)
        {
            return Window.GetWindow(ele);
        }

        public static Exception Process(this Control Control, Action act)
        {
            Window Window = Control.GetWindow();
            return Window.Process(act);
        }
    }
}
