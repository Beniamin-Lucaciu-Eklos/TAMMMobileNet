using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class ApnForUniTSAttribute : ApnBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.APN;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN };

        public ApnForUniTSAttribute(IDevice device)
            : this(new byte[] { 0, 0, 25, 4, 0, 255 }, 45, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ApnForUniTSAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
