using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Generics
{
    public static class Extensions
    {
        public static void EveryOther<T>(this IEnumerable<T> items, Action<T, T> act)
        {
            List<T> itemList = items.ToList();
            for (int i = 0; i < itemList.Count(); i += 2)
                act?.Invoke(itemList[i], itemList[i + 1]);
        }
        public static void Every<T>(this IEnumerable<T> items, Action<T> act)
        {
            List<T> itemList = items.ToList();
            for (int i = 0; i < itemList.Count(); i ++)
                act?.Invoke(itemList[i]);
        }
    }
}
