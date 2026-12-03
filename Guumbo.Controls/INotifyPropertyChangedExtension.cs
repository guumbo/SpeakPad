using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Controls
{
    public static class INotifyPropertyChangedExtension
    {
        static bool PropertyChanging = false;
        static bool IsInvoking = false;
        // Create the OnPropertyChanged method to raise the event
        // The calling member's name will be used as the parameter.
        public static void ChangedProperty(this object parent, [CallerMemberName] string name = null)
        {
            string prpName = "PropertyChanged";
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            //if (!PropertyChanging)
            //{
            IOnPropertyChanged ip = parent as IOnPropertyChanged;
            EventInfo evt = parent.GetType().GetEvent(prpName);
            if (evt != null)
            {
                if (!IsInvoking)
                {
                    IsInvoking = true;
                    FieldInfo dlf = parent.GetType().GetField(prpName, flags);
                    object obje = dlf.GetValue(parent);
                    PropertyChangedEventHandler handler = obje as PropertyChangedEventHandler;
                    handler?.Invoke(parent, new PropertyChangedEventArgs(name));
                    IsInvoking = false;
                }
            }
            //}
        }
        public static object GetProperty(this IOnPropertyChanged parent, [CallerMemberName] string name = null)
        {
            object retval = parent.Props[name];
            return retval;
        }
        public static void SetPropertyChanged(this object parent, object value, [CallerMemberName] string name = null)
        {
            IOnPropertyChanged chgParent = parent as IOnPropertyChanged;
            if (!PropertyChanging)
            {
                PropertyChanging = true;
                PropertyInfo prp = parent.GetType().GetProperty(name);
                chgParent.Props[name] = value;
                parent.ChangedProperty(name);
                PropertyChanging = false;
            }
        }
        public static void InitializePropertyChanged(this IOnPropertyChanged parent)
        {
            parent.Props = new PropBag();
            parent.PropertyChanged += (s, e) =>
            {
                s.ChangedProperty();
            };
        }
    }
}
