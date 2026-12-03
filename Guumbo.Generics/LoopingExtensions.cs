using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Generics
{
    public static class GenericLoopinExtensions
    {
        public static void ForEach<T>(this IEnumerable list, Action<T> act)
        {
            List<T> listOf = new List<T>();
            foreach (T item in list)
                listOf.Add(item);
            listOf.ForEach(i => act(i));
        }
        public static void ForEach<T>(this IEnumerable<T> list, Action<T> act)
        {
            list.ToList<T>().ForEach(i => act(i));
        }
        public static void ForEach(this int iterations, Action<int> act)
        {
            for (int i = 0; i < iterations; i++)
                act(i);
        }
        /// <summary>
        /// returns list of T with each item from given created via fn
        /// </summary>
        /// <typeparam name="U"></typeparam>
        /// <typeparam name="T"></typeparam>
        /// <param name="given"></param>
        /// <param name="fn"></param>
        /// <returns></returns>
        public static List<T> For<U, T>(this List<U> given, Func<List<U>, int, T> fn)
        {
            List<T> retval = new List<T>();
            for (int i = 0; i < given.Count(); i++)
                retval.Add(fn(given, i));
            return retval;
        }
        public static void For<T>(this IEnumerable<T> given, Action<int, T> act)
        {
            int i = 0;
            foreach(T item in given)
            {
                act?.Invoke(i, item);
                i++;
            }
        }
        public static void ForEven<T>(this IEnumerable<T> enumerable, Action<T, T> act)
        {
            List <T> items = enumerable.ToList();
            for (int i = 0; i < items.ToList().Count; i += 2)
                act(items[i], items[i + 1]);
        }
        public static void ForEven<T>(this IList<T> items, Action<T, T> act)
        {
            for (int i = 0; i < items.Count; i += 2)
                act(items[i], items[i + 1]);
        }
        public static void ForAll<T>(this IList<T> items, Action<T> act)
        {
            for (int i = 0; i < items.Count; i++)
                act(items[i]);
        }
        public static void ForAll<T>(this IEnumerable<T> items, Action<T> act)
        {
            foreach (T item in items)
                act(item);
        }
        public static void ForAll(this int limit, Action<int> act)
        {
            for (int i = 0; i < limit; i++)
                act(i);
        }
        public static List<T> ToListDirectional<T>(this IEnumerable given, SortDirection Direction, Action<T> Act)
            where T : class
        {
            List<T> retval = new List<T>();
            List<object> givenList = new List<object>();
            foreach (var item in given)
                givenList.Add(item);
            int count = givenList.Count;
            if (Direction == SortDirection.Ascending)
            {
                for (int i = 0; i < count; i++)
                {
                    T tItem = givenList[i] as T;
                    retval.Add(tItem);
                    Act?.Invoke(tItem);
                }
            }
            else if (Direction == SortDirection.Descending)
            {
                for (int i = count - 1; i > -1; i--)
                {
                    T tItem = givenList[i] as T;
                    retval.Add(tItem);
                    Act?.Invoke(tItem);
                }
            }
            return retval;
        }
    }
}
