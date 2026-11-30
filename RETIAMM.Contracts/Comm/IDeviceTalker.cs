using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Comm
{
    public interface IDeviceTalker<TProperty, TSettings>
        where TProperty : IDeviceField
        where TSettings : ILayerSettings
    {
        ITaskResult<ConnectionStatus> Connect(TSettings settings, IDevice device);
        void Disconnect(TSettings settings, IDevice device);
        ITaskResult<TProperty[]> Read(TSettings settings, IDevice device, params TProperty[] properties);
        ITaskResult<TProperty[]> Write(TSettings settings, IDevice device, params TProperty[] properties);
        bool IsPhysicalLayerConnected { get; }
        bool IsProtocolLayerConnected { get; }
    }
}