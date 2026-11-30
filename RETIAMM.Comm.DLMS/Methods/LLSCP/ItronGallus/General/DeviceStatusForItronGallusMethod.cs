using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Methods.LLSCP.ItronGallus.General
{
    public class DeviceStatusForItronGallusMethod : DeviceStatusMethod
    {
        public DeviceStatusForItronGallusMethod(IDevice device)
            : base(new byte[] { 0, 0, 10, 1, 102, 255 }, 9, 1, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForItronGallusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}