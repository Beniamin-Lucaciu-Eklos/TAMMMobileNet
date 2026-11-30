using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.General
{
    public class ApnForItronLLSCPAttribute : ApnBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.APN;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN };

        public ApnForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 1, 128, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
