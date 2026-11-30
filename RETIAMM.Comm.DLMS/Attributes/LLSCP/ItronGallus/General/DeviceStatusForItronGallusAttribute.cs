using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class DeviceStatusForItronGallusAttribute : DeviceStatusAttribute
    {
        public DeviceStatusForItronGallusAttribute(IDevice device)
            : base(new byte[] { 7, 0, 96, 52, 0, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            const byte NotConfigured = 3;
            const byte Maintenance = 4;
            const byte Normal = 6;
            byte byValue = (byte)value;

            if (byValue == NotConfigured)
                Value = DeviceStatus.NotConfigured;
            else if (byValue == Maintenance)
                Value = DeviceStatus.Maintenance;
            else if (byValue == Normal)
                Value = DeviceStatus.Normal;
            else
                Value = DeviceStatus.InError;
        }
    }
}