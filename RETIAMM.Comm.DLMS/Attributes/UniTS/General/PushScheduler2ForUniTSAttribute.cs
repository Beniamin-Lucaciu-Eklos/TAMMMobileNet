using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using TSM;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PushScheduler2ForUniTSAttribute : PushSchedulerBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_WAKE_UP2;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_WAKE_UP2 };

        public PushScheduler2ForUniTSAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PushScheduler2ForUniTSAttribute(IDevice device, MicroOperationParam microOpeParam, ModelParam[] modelParams)
           : base(new byte[] { 0, 2, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushScheduler1ForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}