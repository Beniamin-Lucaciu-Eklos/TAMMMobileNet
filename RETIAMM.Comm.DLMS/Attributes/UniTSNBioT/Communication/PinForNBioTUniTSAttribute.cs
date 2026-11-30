using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class PinForNBIoTUniTSAttribute : PinForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PIN_NBIoT };

        public PinForNBIoTUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 1, 25, 4, 0, 255 }, 45, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinForNBIoTUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
