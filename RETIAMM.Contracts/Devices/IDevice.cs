using RETIAMM.Contracts.IValue;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Devices
{
    public interface IDevice : IDeviceValues
    {
        IWorkOrder Parent { get; }

        bool MustBeRefreshedFor(IDeviceSequence sequence);
    }
}
