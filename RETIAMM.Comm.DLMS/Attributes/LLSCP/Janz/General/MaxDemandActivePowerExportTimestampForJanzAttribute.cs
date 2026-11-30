using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class MaxDemandActivePowerExportTimestampForJanzAttribute : MaxDemandActivePowerExportTimestampBaseAttribute
    {
        public MaxDemandActivePowerExportTimestampForJanzAttribute(IDevice device)
            : base(new byte[] { 1, 0, 2, 6, 0, 255 }, 4, 5, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MaxDemandActivePowerExportTimestampForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
