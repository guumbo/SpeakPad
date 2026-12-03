using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Guumbo.Generics
{
    public static class ConversionExtensions
    {
        public static T To<T>(this DataRow given)
            where T:class,new()
        {
            T retval = new T();
            foreach(DataColumn col in given.Table.Columns)
            {
                PropertyInfo prp = typeof(T).GetProperty(col.ColumnName);
                if (prp == null)
                    continue;
                    //throw new KeyNotFoundException($"Property not found [{col.ColumnName}] in model [{typeof(T).Name}]");
                if(prp.PropertyType.IsValueType 
                    | prp.PropertyType.In(typeof(string),typeof(DateTime))
                    )
                    try
                    {
                        if(given[col.ColumnName] == DBNull.Value)
                            prp.SetValue(retval, null);
                        else
                            prp.SetValue(retval, given[col.ColumnName]);
                    }
                    catch
                    {
                        var cvts = TypeDescriptor.GetConverter(prp.PropertyType);
                        var v = cvts.ConvertFromString(given[col.ColumnName]+"");
                        prp.SetValue(retval, v);
                    }
            }
            return retval;
        }
        public static T To<T>(this object given, object defaultValue = null)
        {
            T retval = default(T);
            if (given == DBNull.Value || given == null)
                if (defaultValue == null)
                    retval = default(T);
                else 
                    retval= (T)defaultValue;
            else if (typeof(T).IsPrimitive)
                retval = (T)given;
            else if (typeof(T).IsClass)
                retval = (T)Convert.ChangeType(given,typeof(T));
            return retval;    
        }
        public static T To<T>(this object given)
            where T : struct
        {
            object givenValue = given ?? default(T);
            T retval = (T)Convert.ChangeType(givenValue, typeof(T));
            return retval;
        }
        public static T As<T>(this object given)
            where T : class
        {
            object givenValue = given ?? default(T);
            T retval = (T)Convert.ChangeType(givenValue, typeof(T));
            return retval;
        }
        public static object To(this object value, Type T)
        {
            object retval = null;
            var cvtr = TypeDescriptor.GetConverter(T);
            retval = cvtr.ConvertFrom(value);
            return retval;
        }
    }
}
