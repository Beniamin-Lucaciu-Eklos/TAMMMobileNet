using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public class DeviceValue<TValue> : ValueInfo<TValue>, IDeviceValue<TValue>
    {
        public DeviceValue(string propertyName)
            : this(null, propertyName, true, null)
        {
        }

        public DeviceValue(string propertyName, bool validationEnabled)
            : this(null, propertyName, validationEnabled, null)
        {
        }

        public DeviceValue(IValueInfoValidationContext parent, string propertyName, bool validationEnabled)
            : this(parent, propertyName, validationEnabled, null)
        {
        }

        public DeviceValue(IValueInfoValidationContext parent, string propertyName, bool validationEnabled, Func<DeviceValue<TValue>, IValueInfoBehavior> getBehavior)
            : base(parent, propertyName, validationEnabled, vi => getBehavior != null ? getBehavior((DeviceValue<TValue>)vi) : null)
        {
            ValueException = IValueConstants.DefaultException;
        }

        public new IDevice Parent { get; protected set; }
    }
}
