using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class ApnForUniTSNBIoTAttribute : ApnForUniTSAttribute
    {
        protected static new readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.APN;
        protected static new readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_NBIoT };

        public ApnForUniTSNBIoTAttribute(IDevice device)
            : base(new byte[] { 0, 1, 25, 4, 0, 255 }, 45, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForUniTSNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

}
