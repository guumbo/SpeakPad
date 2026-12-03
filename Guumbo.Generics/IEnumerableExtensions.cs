using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Generics
{
    public static class IEnumerableExtensions
    {
        public static List<T> ToList<T>(this InternalDataCollectionBase items)
        {
            List<T> retval = new List<T>();
            foreach (T item in items)
                retval.Add(item);
            return retval;
        }
        public static void AddRange<T>(this IList list, params T[] items)
        {
            for (int i = 0; i < items.Length; i++)
                list.Add(items[i]);
        }
        public static List<T> ToList<T>(this ICollection items, Action<T> act)
        {
            List<T> retval = new List<T>();
            foreach (T item in items)
            {
                retval.Add(item);
                act?.Invoke(item);
            }
            return retval;
        }
        public static List<object> ToObjectList(this IEnumerable items, Action<object> act=null)
        {
            List<object> retval = new List<object>();
            foreach (object item in items)
            {
                retval.Add(item);
                act?.Invoke(item);
            }
            return retval;
        }
    }
}
