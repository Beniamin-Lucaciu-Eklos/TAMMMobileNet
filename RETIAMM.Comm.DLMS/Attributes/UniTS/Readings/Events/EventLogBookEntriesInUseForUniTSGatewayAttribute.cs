using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventLogBookEntriesInUseForUniTSGatewayAttribute : EventLogBookEntriesInUseForUniTSAttribute
    {
        public EventLogBookEntriesInUseForUniTSGatewayAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 7, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventLogBookEntriesInUseForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
