using System;

namespace RETIAMM.Contracts.Devices
{
    public interface IDeviceLocalTime: IDeviceValue<DateTime>
    {
        DateTime ActualValue { get; }
    }
}