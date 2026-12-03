using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Generics
{
    public static class DictionaryExtensions
    {
        public static List<KeyValuePair<K,V>> AddRange<K,V>(this IDictionary<K,V> dictionary
            ,params KeyValuePair<K,V>[] values)
        {
            List<KeyValuePair<K, V>> retval = new List<KeyValuePair<K, V>>();
            values.ForEach(i => {
                dictionary.Add(i.Key,i.Value);
                retval.Add(i);
            });
            return retval;
        }
    }
}
