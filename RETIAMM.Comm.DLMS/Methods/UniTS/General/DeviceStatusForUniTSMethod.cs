using RETIAMM.Comm.Dlms.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.General
{
    public class DeviceStatusForUniTSMethod : DeviceStatusMethod
    {
        public DeviceStatusForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}