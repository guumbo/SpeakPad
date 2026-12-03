using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Generics
{
    public static class ComparisonExtensions
    {
        public static bool In<T>(this T needle, params T[] hayStack)
        {
            return hayStack.Contains(needle);
        }
        public static List<T> Top<T>(this IEnumerable<T> list, int count)
        {
            List<T> retval = list.OrderByDescending(s => s).Take(count).ToList();
            return retval;
        }
        public static List<T> Bottom<T>(this IEnumerable<T> list, int count)
        {
            List<T> retval = list.OrderBy(s => s).Take(count).ToList();
            return retval;
        }
    }
}
