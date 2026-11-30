using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.General
{
    public class VBForItronLLSCPAttribute : VBForUniTSAttribute
    {
        public VBForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 7, 0, 11, 83, 0, 255 }, 3, 2, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VBForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}