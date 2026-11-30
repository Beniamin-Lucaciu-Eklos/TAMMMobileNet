using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class IMFrameCounterForUniTSAttribute : IMFrameCounterBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.IM_FRAME_COUNTER;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.IM_FRAME_COUNTER };

        public IMFrameCounterForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 43, 1, 3, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        { }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IMFrameCounterForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}