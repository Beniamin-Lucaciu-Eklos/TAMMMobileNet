using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class DeviceStatusForUniTSAttribute : DeviceStatusAttribute
    {
        public DeviceStatusForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 96, 5, 0, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
