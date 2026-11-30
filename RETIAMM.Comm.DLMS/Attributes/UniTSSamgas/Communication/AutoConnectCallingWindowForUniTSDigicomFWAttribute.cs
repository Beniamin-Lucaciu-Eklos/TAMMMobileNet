using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Communication;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectCallingWindowForUniTSDigicomFWAttribute : AutoConnectCallingWindowBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.WAKE_UP1;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP1_DIGICOM_FW };

        public AutoConnectCallingWindowForUniTSDigicomFWAttribute(IDevice device)
        : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public AutoConnectCallingWindowForUniTSDigicomFWAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
        : base(device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindowForUniTSDigicomFWAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMSWindowElement CreateDisabledWindowElement()
        {
            return DLMSWindowElement.CreateDisabledForSamgasWithDigicomFw();
        }
    
    }
}