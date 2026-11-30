using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class LTEMonitoringUniTSQoSAttribute : DLMSAttribute<LTEQualityOfService>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LTE_QOS_MONITORING };

        public LTEMonitoringUniTSQoSAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public LTEMonitoringUniTSQoSAttribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 11, 0, 255 }, 151, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LTEMonitoringUniTSQoSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new LTEQualityOfService((object[])value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LteQualityOfService.SetValue(Value);
        }

        public override LTEQualityOfService Value { get; protected set; }
    }
}
