using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class LdnForUniTSAttribute : LdnBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.SRN;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LDN };

        public LdnForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 42, 0, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LdnForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
