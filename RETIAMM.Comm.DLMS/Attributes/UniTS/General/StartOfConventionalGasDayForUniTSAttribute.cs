using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class StartOfConventionalGasDayForUniTSAttribute : StartOfConventionalGasDayBaseAttribute
    {
        public StartOfConventionalGasDayForUniTSAttribute(IDevice device)
            : base(DLMSDateTimeProtocolMode.AsDateTimeFormat, new byte[] { 7, 0, 0, 9, 3, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
