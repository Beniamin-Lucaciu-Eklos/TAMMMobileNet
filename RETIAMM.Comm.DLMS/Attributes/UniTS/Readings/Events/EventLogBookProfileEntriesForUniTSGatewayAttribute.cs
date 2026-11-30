using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventLogBookProfileEntriesForUniTSGatewayAttribute : EventLogBookProfileEntriesForUniTSAttribute
    {
        public EventLogBookProfileEntriesForUniTSGatewayAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 8, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventLogBookProfileEntriesForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
