using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Valve
{
    public class NumberOfDaysWithoutCommsThresholdForUniTSAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD };

        public NumberOfDaysWithoutCommsThresholdForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 5, 255 }, 21, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NumberOfDaysWithoutCommsThresholdForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateArray(TSM.DLMS.TypedValue.CreateSimple(this.Value)); } }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(((object[])value)[0]);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort numberOfDays = valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value != null ? valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value.Value : (ushort)0;
            SetValue(numberOfDays);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.SetValue(Value != 0 ? Value : (ushort?)null, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.SetValue(valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value, valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.ValveNumberOfDaysWithoutCommsThreshold.Value, false);
        }
    }
}