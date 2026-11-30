using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class ManualCommunicationParametersForUniTSAttribute : DLMSAttribute<ManualCommunicationParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MANUAL_COMMUNICATION_PARAMETERS };

        private ushort? _sacManualCommunicationDefaultDelay;
        private byte? _sacManualCommunicationDefaultPushIndex;

        public ManualCommunicationParametersForUniTSAttribute(IDevice device)
        : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ManualCommunicationParametersForUniTSAttribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 94, 39, 53, 255 }, 1, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
            _sacManualCommunicationDefaultDelay = device.Model.SacManualCommunicationDefaultDelay;
            _sacManualCommunicationDefaultPushIndex = device.Model.SacManualCommunicationDefaultPushIndex;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ManualCommunicationParametersForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateStruct
                (
                    TSM.DLMS.TypedValue.CreateSimple(Value.delay.Value),
                    TSM.DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)Value.pushSetupIndex.Value, (byte)25, (byte)9, (byte)0, (byte)255 })
                );
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            this.Value = new ManualCommunicationParameters();

            this.Value.delay = valuesForWriting.SacCommunicationTestWithCommunicationParameterManualDelay.Value != null ?
                               valuesForWriting.SacCommunicationTestWithCommunicationParameterManualDelay.Value : _sacManualCommunicationDefaultDelay;

            this.Value.pushSetupIndex = valuesForWriting.SacCommunicationTestWithCommunicationParameterManualPushIndex.Value != null ?
                                        valuesForWriting.SacCommunicationTestWithCommunicationParameterManualPushIndex.Value : _sacManualCommunicationDefaultPushIndex;
        }

        public override ManualCommunicationParameters Value { get; protected set; }
    }
}
