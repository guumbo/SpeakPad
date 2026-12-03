using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Guumbo.Controls
{
    public static class CustomControlsExtensions
    {
        public static Dictionary<bool, Visibility> Visibility = new Dictionary<bool, Visibility>
        {
            {false,System.Windows.Visibility.Collapsed },
            {true,System.Windows.Visibility.Visible },
        };
    }
}
