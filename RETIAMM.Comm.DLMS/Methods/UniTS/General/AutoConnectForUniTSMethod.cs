using RETIAMM.Comm.Dlms.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.General
{
    public class AutoConnectForUniTSMethod : AutoConnectMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_COMM_TEST };

        public AutoConnectForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = 0;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
