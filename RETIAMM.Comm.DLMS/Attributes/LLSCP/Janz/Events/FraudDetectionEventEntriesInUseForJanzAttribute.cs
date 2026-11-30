using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events
{
    public class FraudDetectionEventEntriesInUseForJanzAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FRAUD_EVENT_ENTRIES_IN_USE };

        public FraudDetectionEventEntriesInUseForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 99, 98, 1, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FraudDetectionEventEntriesInUseForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.FraudDetectionEventEntriesInUse.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.FraudDetectionEventEntriesInUse.Invalidate(exInvalidate);
        }
    }
}