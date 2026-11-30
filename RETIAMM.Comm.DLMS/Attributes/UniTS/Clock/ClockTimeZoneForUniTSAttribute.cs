using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Clock
{
    public class ClockTimeZoneForUniTSAttribute : ClockTimeZoneBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CLOCK_TZONE;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.TZONE };

        public ClockTimeZoneForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {

        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockTimeZoneForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
