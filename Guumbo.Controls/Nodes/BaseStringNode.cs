using Guumbo.Controls.Nodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls.Nodes
{
    public class BaseStringNode : BaseNode<string>
    {
        public BaseStringNode(string Item) : base(Item)
        {
            Header = Item;
        }
    }
}
