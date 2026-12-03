using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public static class TabItemExtensions
    {
        public static void SelectTab(this TabItem item)
        {
            TabControl ctl = item.Parent as TabControl;
            ctl.SelectedItem = item;
        }
    }
}
