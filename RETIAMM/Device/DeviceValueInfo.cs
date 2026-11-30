using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device
{
    public class DeviceValueInfo<TValue> : RETIAMMValueInfo<TValue>
    {
        public DeviceValueInfo(RETIAMMViewModelBase parent, string name)
            : this(parent, name, null)
        {
        }

        public DeviceValueInfo(RETIAMMViewModelBase parent, string name, Func<DeviceValueInfo<TValue>, IValueInfoBehavior> getBehavior)
            : base(parent, name, vi => getBehavior != null ? getBehavior((DeviceValueInfo<TValue>)vi) : null)
        {
        }
    }
}
