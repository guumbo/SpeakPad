using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls.Nodes
{
    public class DynamicListNode : BaseNode<List<dynamic>>
    {
        public string CaptionName { get; private set; }

        public DynamicListNode(List<dynamic> List,string CaptionName) : base(List)
        {
            this.CaptionName = CaptionName;
        }
    }
}
