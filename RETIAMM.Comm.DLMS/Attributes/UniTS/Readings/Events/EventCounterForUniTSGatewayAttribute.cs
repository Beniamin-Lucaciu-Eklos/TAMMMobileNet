using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventCounterForUniTSGatewayAttribute : EventCounterForUniTSAttribute
    {
        public EventCounterForUniTSGatewayAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 15, 2, 255 }, 1, 2, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventCounterForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}