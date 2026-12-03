using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public class TextArea : TextBox
    {
        public TextArea()
        {
            AcceptsReturn = true;
            TextWrapping = System.Windows.TextWrapping.NoWrap;
            HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
            VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
        }
    }
}
