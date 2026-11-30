using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Services;

namespace RETIAMM.Common.Devices
{
    public abstract class DeviceAdapterBase<TField, TSettings> : IDeviceAdapter
        where TField : IDeviceField
        where TSettings : ILayerSettings
    {
        public DeviceAdapterBase(IDevice device, IPhysicalConnectionCreator physicalConnectionCreator, IAMMServiceProxy svcAMM)
        {
            Device = device;
            PhysicalConnectionCreator = physicalConnectionCreator;
            AMMService = svcAMM;
        }

        public IPhysicalConnectionCreator PhysicalConnectionCreator { get; private set; }

        public TSettings CurrentSettings { get; set; }

        public abstract PROTValues Protocol { get; }

        public IDevice Device { get; set; }

        public IAMMServiceProxy AMMService { get; private set; }

        public abstract void DisconnectTalker(TSettings settings);

        public abstract void Dispose();
    }
}