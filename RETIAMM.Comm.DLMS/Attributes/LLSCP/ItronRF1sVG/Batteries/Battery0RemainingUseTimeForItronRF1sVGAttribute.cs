using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Batteries;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Batteries
{
    public class Battery0RemainingUseTimeForItronRF1sVGAttribute : Battery0RemainingUseTimeBaseAttribute
    {
        public Battery0RemainingUseTimeForItronRF1sVGAttribute(IDevice device)
            : base(new byte[] { 0, 1, 96, 6, 6, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery0RemainingUseTimeForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort typedValue = (ushort)value;
            Value = (uint) typedValue / 100;
        }
    }
}