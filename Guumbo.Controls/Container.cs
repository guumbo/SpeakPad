using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public class Container<T>:Label
        where T:FrameworkElement
    {
        public Container(T Content)
        {
            this.Content = Content;
        }
    }
}
