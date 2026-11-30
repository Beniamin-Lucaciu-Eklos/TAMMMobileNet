using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Batteries;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Batteries
{
    public class Battery0RemainingUseTimeForUniTSAttribute : Battery0RemainingUseTimeBaseAttribute
    {
        public Battery0RemainingUseTimeForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 6, 6, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery0RemainingUseTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
