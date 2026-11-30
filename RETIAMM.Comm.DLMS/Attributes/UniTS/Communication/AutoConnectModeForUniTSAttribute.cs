using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectModeForUniTSAttribute : DLMSAttribute<DLMSAutoConnectMode>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.ENABLE_SAC_COMMUNICATION;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.ENABLE_SAC_COMMUNICATION };

        public AutoConnectModeForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectModeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateEnum((byte)Value); } }

        protected override void OnAcquireValue(object value)
        {
            Value = (DLMSAutoConnectMode)value;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.SACCommunicationEnabled.Value ? DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod : DLMSAutoConnectMode.NoAutoDialling);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SACCommunicationEnabled.SetValue(Value == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SACCommunicationEnabled.SetValue(valuesForWriting.SACCommunicationEnabled.Value, valuesForWriting.SACCommunicationEnabled.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SACCommunicationEnabled.Invalidate(exInvalidate);
        }

        public override DLMSAutoConnectMode Value { get; protected set; }
    }
}
