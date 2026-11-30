using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Common.IValue
{
    public class ValueInfoPropertyChangedEventArgs : PropertyChangedEventArgs
    {
        public static ValueInfoPropertyChangedEventArgs Create(string propertyName)
        {
            return new ValueInfoPropertyChangedEventArgs(propertyName);
        }

        public static ValueInfoPropertyChangedEventArgs Create<TProperty>(Expression<Func<TProperty, Object>> property)
        {
            return new ValueInfoPropertyChangedEventArgs(property.GetPropertyName());
        }

        public static ValueInfoPropertyChangedEventArgs Create<TProperty>(Expression<Func<TProperty, Object>> property, bool needsValidation)
        {
            return new ValueInfoPropertyChangedEventArgs(property.GetPropertyName(), needsValidation);
        }

        public ValueInfoPropertyChangedEventArgs(string propertyName)
            : base(propertyName)
        {
        }

        public ValueInfoPropertyChangedEventArgs(string propertyName, bool needsValidation)
            : base(propertyName)
        {
            this.NeedsValidation = needsValidation;
        }

        public bool NeedsValidation { get; set; }
    }
}
