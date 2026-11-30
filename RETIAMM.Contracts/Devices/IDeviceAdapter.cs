using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Services;
using System;
namespace RETIAMM.Contracts.Devices
{
    public interface IDeviceAdapter : IDisposable
    {
        PROTValues Protocol { get; }
        IDevice Device { get; set; }

        IAMMServiceProxy AMMService { get; }
    }
}
