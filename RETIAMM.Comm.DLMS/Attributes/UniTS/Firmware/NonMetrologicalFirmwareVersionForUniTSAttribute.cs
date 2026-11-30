using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class NonMetrologicalFirmwareVersionForUniTSAttribute : NonMetrologicalFirmwareVersionAttribute
    {
        public NonMetrologicalFirmwareVersionForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 1, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}