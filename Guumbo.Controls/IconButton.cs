using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using drw = System.Drawing;

namespace Guumbo.Controls
{
    public class IconButton : Button
    {
        private ImageSource _Source;
        public ImageSource Source
        {
            get => _Source;
            set
            {
                _Source = value;
                if (Source != null)
                    Icon = _Source.ToIcon();
            }
        }

        private drw.Icon _Icon;
        public drw.Icon Icon
        {
            get => _Icon;
            set
            {
                _Icon = value;
                if (_Icon != null)
                    Image = value.ToImage();
            }
        }
        public Image Image
        {
            get => Content as Image;
            set => Content = value;
        }

        public IconButton() { }

        public IconButton(drw.Icon Icon)
        {
            this.Icon = Icon;
        }
    }
}
