using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Communication;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectCallingWindowForUniTSAttribute : AutoConnectCallingWindowBaseAttribute
    {
        protected static readonly MicroOperationParam _SupportedMicroOpeParam = MicroOperationParam.WAKE_UP1;
        protected static readonly ModelParam[] _SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP1 };

        public AutoConnectCallingWindowForUniTSAttribute(IDevice device)
            : this(device, _SupportedMicroOpeParam, _SupportedModelParams)
        {
        }

        public AutoConnectCallingWindowForUniTSAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
        : base(device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindowForUniTSAttribute), _SupportedMicroOpeParam, _SupportedModelParams);
        }

        protected override DLMSWindowElement CreateDisabledWindowElement()
        {
            return DLMSWindowElement.CreateDisabledForUniTS();
        }
    }
}