using System;
using System.Collections.Generic;
using drw = System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Reflection;

namespace Guumbo.Controls
{
    public static class ImageExtensions
    {
        public static BitmapImage ToBmp(this string path)
        {
            Uri url = new Uri(path, UriKind.Relative);
            BitmapImage retval = new BitmapImage(url);
            return retval;
        }

        public static ImageSource ToImageSource(this System.Drawing.Icon icon)
        {
            ImageSource imageSource = null;
            try
            {
                imageSource = Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
            catch { }

            return imageSource;
        }

        public static Image ToImage(this drw.Icon i)
        {
            Image retval = new Image()
            {
                Source = i.ToImageSource()
            };
            return retval;
        }
        public static drw.Icon ToIcon(this ImageSource source)
        {
            string typ = source.GetType().Name;
            PropertyInfo prpDec = source.GetType().GetProperty("Decoder");
            string path = (prpDec.GetValue(source) + "").Split(',').Last();
            drw.Icon retval = path.ToIcon();
            return retval;
        }
        public static drw.Icon ToIcon(this string path)
        {
            drw.Icon retval = null;
            Uri url = new Uri(path, UriKind.Relative);
            try
            {
                Stream iconStream = Application.GetResourceStream(url).Stream;
                retval = new System.Drawing.Icon(iconStream);
            }
            catch
            {

            }
            return retval;
        }
    }
}
