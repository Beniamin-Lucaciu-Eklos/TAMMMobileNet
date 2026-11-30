using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Firmware
{
    public class NonMetrologicalFirmwareVersionForItronRF1sVGAttribute : NonMetrologicalFirmwareVersionAttribute
    {
        public NonMetrologicalFirmwareVersionForItronRF1sVGAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 16, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            Value = byValue.ToASCIIDecodedStringEmptyIfNull();
        }
    }
}