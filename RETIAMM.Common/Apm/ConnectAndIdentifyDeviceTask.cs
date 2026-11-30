using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Apm
{
    public abstract class ConnectAndIdentifyDeviceTask<TSettings> : TaskBase<ConnectionStatus> where TSettings : ILayerSettings
    {
        public ConnectAndIdentifyDeviceTask(PhysicalLayer physicalLayer, TSettings settings, IDevice device)
        {
            PhysicalLayer = physicalLayer;
            Settings = settings;
            Device = device;
        }

        protected PhysicalLayer PhysicalLayer { get; private set; }

        protected TSettings Settings { get; private set; }

        protected IDevice Device { get; private set; }

        protected override ConnectionStatus DefaultResult { get { return ConnectionStatus.Disconnected; } }
    }
}