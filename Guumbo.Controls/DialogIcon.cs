using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public class DialogIcon
    {
        public System.Drawing.Icon Icon { get; set; }
        public string Title { get; set; }

        public DialogIcon(System.Drawing.Icon Icon, string Title)
        {
            this.Icon = Icon;
            this.Title = Title;
        }
    }
}
