using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class VEForItronGallusAttribute : VEForUniTSAttribute
    {
        public VEForItronGallusAttribute(IDevice device)
            : base(new byte[] { 7, 0, 12, 83, 0, 255 }, 3, 2, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VEForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}