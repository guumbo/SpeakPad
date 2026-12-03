using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls.Nodes
{
    public class DynamicItemNode : BaseNode<IDictionary<string,object>>
    {
        public string CaptionName { get; set; }
        public DynamicItemNode(IDictionary<string, object> Item,string CaptionName) : base(Item)
        {
            this.CaptionName = CaptionName;
            Header = Item[CaptionName];
        }
    }
}
