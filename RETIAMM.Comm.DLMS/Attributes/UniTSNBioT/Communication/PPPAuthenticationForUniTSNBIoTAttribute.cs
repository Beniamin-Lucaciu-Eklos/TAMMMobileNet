using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class PPPAuthenticationForUniTSNBIoTAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static new readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.APN_USN;
        protected static new readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_USN_NBIoT };

        public PPPAuthenticationForUniTSNBIoTAttribute(IDevice device)
            : base(new byte[] { 0, 1, 25, 3, 0, 255 }, 44, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}