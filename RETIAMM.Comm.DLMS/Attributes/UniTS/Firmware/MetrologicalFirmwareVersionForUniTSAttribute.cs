using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class MetrologicalFirmwareVersionForUniTSAttribute : MetrologicalFirmwareVersionAttribute
    {
        public MetrologicalFirmwareVersionForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalFirmwareVersionForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
