using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public class PropBag
    {
        private Dictionary<string, object> Items { get; set; } = new Dictionary<string, object>();
        public object this[string name]
        {
            get
            {
                if (!Items.ContainsKey(name))
                    Items.Add(name, null);
                return Items[name];
            }
            set
            {
                if (!Items.ContainsKey(name))
                    Items.Add(name, null);
                Items[name] = value;
            }
        }
    }
}
