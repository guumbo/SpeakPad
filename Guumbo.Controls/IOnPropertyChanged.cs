using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public interface IOnPropertyChanged : INotifyPropertyChanged
    {
        PropBag Props { get; set; }

        //void OnPropertyChanged([CallerMemberName] string name = null);
        //void SetPropertyChanged(object value, [CallerMemberName] string name = null);
    }
}
