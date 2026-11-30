using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Events
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class MediatorMessageSinkAttribute : Attribute
    {
        public MediatorMessageSinkAttribute()
        {
            MessageKey = null;
        }

        public MediatorMessageSinkAttribute(string messageKey)
        {
            MessageKey = messageKey;
        }

        public object MessageKey { get; private set; }
    }
}
