using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Guumbo.Controls
{
    public static class GridUnitTypeExtensions
    {
        public static GridLength ToLength(this GridUnitType unitType)
        {
            GridLength retval = new GridLength(100, unitType);
            return retval;
        }
    }
}
