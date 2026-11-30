using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Clock
{
    public class ClockDaylightSavingsDeviationForUniTSAttribute : ClockDaylightSavingsDeviationAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.AUTO_DLS_DEVIATION;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.AUTO_DLS };

        public ClockDaylightSavingsDeviationForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockDaylightSavingsDeviationForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
