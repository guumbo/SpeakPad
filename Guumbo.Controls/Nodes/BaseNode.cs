using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Guumbo.Controls.Nodes
{
    public class BaseNode<T>:TreeViewItem
        where T:class
    {
        public Dictionary<Type, Func<T, string, string>> TypeActions 
            = new Dictionary<Type, Func<T, string, string>>
        {
        };

        public T Item { get; set; }
        public BaseNode(T Item)
        {
            this.Item = Item;
        }
        public BaseNode(T Item,string CaptionName)
            :this(Item)
        {
            Type key = typeof(T);
            Header = TypeActions[key](Item, CaptionName);
        }
    }
}
