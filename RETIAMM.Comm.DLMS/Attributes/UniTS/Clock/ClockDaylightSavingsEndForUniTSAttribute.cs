using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Clock
{
    public class ClockDaylightSavingsEndForUniTSAttribute : ClockDaylightSavingsEndAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.AUTO_DLS_END;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.AUTO_DLS };

        public ClockDaylightSavingsEndForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockDaylightSavingsEndForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
