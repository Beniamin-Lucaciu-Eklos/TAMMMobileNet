using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.General
{
    public class StartOfConventionalGasDayForItronLLSCPAttribute : StartOfConventionalGasDayBaseAttribute
    {
        public StartOfConventionalGasDayForItronLLSCPAttribute(IDevice device)
            : base(DLMSDateTimeProtocolMode.AsOctetString, new byte[] { 7, 0, 0, 9, 3, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
