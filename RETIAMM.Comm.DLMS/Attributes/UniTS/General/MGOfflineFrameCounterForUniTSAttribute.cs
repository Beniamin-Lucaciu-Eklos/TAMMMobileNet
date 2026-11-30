using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class MGOfflineFrameCounterForUniTSAttribute : MGOfflineFrameCounterBaseAttribute
    {
        public MGOfflineFrameCounterForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 1, 43, 1, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MGOfflineFrameCounterForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}