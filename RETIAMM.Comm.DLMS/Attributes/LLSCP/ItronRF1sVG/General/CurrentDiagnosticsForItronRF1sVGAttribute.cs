using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General
{
    public class CurrentDiagnosticsForItronRF1sVGAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CURRENT_DIAGNOSTIC;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CURRENT_DIAGNOSTIC };

        public CurrentDiagnosticsForItronRF1sVGAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForItronRF1sVGAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray baValue = (BitArray)value;

            Value = new CurrentDiagnosticsFlags();

            Value.SetFlag(CurrentDiagnosticsValues.GenericFailure, baValue.Get(0));
            Value.SetFlag(CurrentDiagnosticsValues.ConversionError, baValue.Get(1));
            Value.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, baValue.Get(2));
            Value.SetFlag(CurrentDiagnosticsValues.TamperingDetected, baValue.Get(3));
            Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, baValue.Get(8));
            Value.SetFlag(CurrentDiagnosticsValues.MeasureOutOfPhysicalWorkingRange, baValue.Get(10));
            Value.SetFlag(CurrentDiagnosticsValues.TamperBatteryCover, baValue.Get(12));
            Value.SetFlag(CurrentDiagnosticsValues.ExternalMeasureConversionUnitFailure, baValue.Get(13));
            Value.SetFlag(CurrentDiagnosticsValues.TamperMagnet, baValue.Get(14));
            Value.SetFlag(CurrentDiagnosticsValues.TamperMetrological, baValue.Get(15));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(Value);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            StringBuilder sbValue = new StringBuilder();

            if (Value.GetFlag(CurrentDiagnosticsValues.GenericFailure))
                sbValue.AppendWithSeparator("GenericSevereCondition", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.ConversionError))
                sbValue.AppendWithSeparator("VolumeConversionAlgorithmFailure", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed))
                sbValue.AppendWithSeparator("ClockSynchronizationFailed", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.TamperingDetected))
                sbValue.AppendWithSeparator("FraudCondition", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete))
                sbValue.AppendWithSeparator("MetrologicalEventRegisterComplete", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.MeasureOutOfPhysicalWorkingRange))
                sbValue.AppendWithSeparator("MeasureOutOfPhysicalWorkingRange", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.TamperBatteryCover))
                sbValue.AppendWithSeparator("TamperBatteryCover", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.ExternalMeasureConversionUnitFailure))
                sbValue.AppendWithSeparator("ExternalMeasureConversionUnitFailure", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.TamperMagnet))
                sbValue.AppendWithSeparator("TamperMagnet", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.TamperMetrological))
                sbValue.AppendWithSeparator("TamperMetrological", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}