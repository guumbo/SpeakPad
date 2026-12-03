using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public static class PanelExtensions
    {
        public static List<FrameworkElement> AddRange(this Panel panel,params FrameworkElement[] elements)
        {
            List<FrameworkElement> retval = elements.ToList();
            retval.ForEach(e => panel.Children.Add(e));
            return retval;
        }
    }
}
