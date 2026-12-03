using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public class MenuItemCheckable:MenuItem
    {
        public object _Item;
        public object Item
        {
            get => _Item;
            set
            {
                _Item = value;
            }
        }
        public MenuItemCheckable()
        {
            IsCheckable = true;
        }
    }
}
