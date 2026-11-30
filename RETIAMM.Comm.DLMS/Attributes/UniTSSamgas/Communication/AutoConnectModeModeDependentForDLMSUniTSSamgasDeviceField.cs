using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;
using RETIAMM.Comm.Dlms.Types.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField : AutoConnectModeForUniTSAttribute
    {
        protected new static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.ENABLE_SAC_COMMUNICATION_MODE_DEPENDENT_SAMGAS };

        public AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.SACCommunicationEnabled.Value ? DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod : DLMSAutoConnectMode.NoAutoDialling);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SACCommunicationEnabled.SetValue(Value == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod
                                                                || Value == DLMSAutoConnectMode.ConnectMethod, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SACCommunicationEnabled.SetValue(valuesForWriting.SACCommunicationEnabled.Value, valuesForWriting.SACCommunicationEnabled.ValueException);
        }
    }
}