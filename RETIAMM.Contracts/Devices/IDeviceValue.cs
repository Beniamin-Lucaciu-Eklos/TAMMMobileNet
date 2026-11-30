using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Devices
{
    public interface IDeviceValue : IValueInfo
    {
        new IDevice Parent { get; }
    }

    public interface IDeviceValue<TValue> : IDeviceValue, IValueInfo<TValue>
    {
        new TValue Value { get; set; }
    }
}
