using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public static class ControlPositioningExtensions
    {
        public static T SetColumn<T>(this T curr, int Number)
            where T : UIElement
        {
            if (curr != null)
                Grid.SetColumn(curr, Number);
            return curr;
        }
        public static T SetRow<T>(this T curr, int Number)
            where T : UIElement
        {
            if (curr != null)
                Grid.SetRow(curr, Number);
            return curr;
        }
        public static T SetGridPosition<T>(this T curr, int x, int y)
            where T : UIElement
        {
            curr.SetColumn(x);
            curr.SetRow(y);
            return curr;
        }
    }
}
