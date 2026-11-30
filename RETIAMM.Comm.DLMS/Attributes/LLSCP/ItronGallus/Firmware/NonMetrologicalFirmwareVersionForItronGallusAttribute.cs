using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.Firmware
{
    public class NonMetrologicalFirmwareVersionForItronGallusAttribute : NonMetrologicalFirmwareVersionAttribute
    {
        public NonMetrologicalFirmwareVersionForItronGallusAttribute(IDevice device)
            : base(new byte[] { 7, 0, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            string fullVersions = byValue.ToASCIIDecodedStringEmptyIfNull();
            int separatorPosition = fullVersions.IndexOf("-");

            Value = fullVersions.Substring(separatorPosition + 1, fullVersions.Length - separatorPosition - 1);
        }
    }
}