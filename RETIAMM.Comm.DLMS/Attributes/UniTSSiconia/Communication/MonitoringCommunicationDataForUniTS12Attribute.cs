using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSiconia.Communication
{
    public class MonitoringCommunicationDataForUniTS12Attribute : DLMSAttribute<DLMSMonitoringCommDataParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MONITORING_COMMUNICATION_DATA };

        public MonitoringCommunicationDataForUniTS12Attribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public MonitoringCommunicationDataForUniTS12Attribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 94, 39, 56, 255 }, 1, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonitoringCommunicationDataForUniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSMonitoringCommDataParameters monitoingCommData = new DLMSMonitoringCommDataParameters();

            monitoingCommData.SetMonitoringCommDataParameters(value);

            this.Value = monitoingCommData;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NumberOfActivations.SetValue(Value.NumberOfActivations);
            valuesForReading.TotalTimeOfActivity.SetValue(Value.TotalTimeOfActivity);
            valuesForReading.NumberOfNetworkRegistrations.SetValue(Value.NumberOfNetworkRegistrations);
            valuesForReading.TotalTimeSpentInNetworkRegistration.SetValue(Value.TotalTimeSpentInNetworkRegistration);
            valuesForReading.NumberOfSentBytes.SetValue(Value.NumberOfSentByte);
            valuesForReading.NumberOfReceivedBytes.SetValue(Value.NumberOfReceivedByte);
            valuesForReading.NumberOfReceivedFirmwarePacket.SetValue(Value.NumberOfReceivedFirmwarePacket);
            valuesForReading.TotalTimeSpentInPaging.SetValue(Value.TotalTimeSpentInPaging);
            valuesForReading.TotalTimeSpentInDeepSleep.SetValue(Value.TotalTimeSpentInDeepSleep);
        }

        public override DLMSMonitoringCommDataParameters Value { get; protected set; }
    }
}
