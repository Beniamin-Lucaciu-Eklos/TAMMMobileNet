using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using System.Collections;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class CurrentDiagnosticsForItronGallusAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CURRENT_DIAGNOSTIC;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CURRENT_DIAGNOSTIC };

        public CurrentDiagnosticsForItronGallusAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForItronGallusAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray baValue = (BitArray)value;

            Value = new CurrentDiagnosticsFlags();

            Value.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, baValue.Get(0));
            Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, baValue.Get(1));
            Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent, baValue.Get(2));
            Value.SetFlag(CurrentDiagnosticsValues.MeasurementAlgorithmInError, baValue.Get(3));
            Value.SetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError, baValue.Get(4));
            Value.SetFlag(CurrentDiagnosticsValues.OverOrReverseFlow, baValue.Get(5));
            Value.SetFlag(CurrentDiagnosticsValues.MemoryError, baValue.Get(6));
            Value.SetFlag(CurrentDiagnosticsValues.CopyOfLeastSignificantBitOfUNITSDeviceStatus, baValue.Get(7));
            Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent, baValue.Get(8));
            Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, baValue.Get(9));
            Value.SetFlag(CurrentDiagnosticsValues.TamperingDetected, baValue.Get(10));
            Value.SetFlag(CurrentDiagnosticsValues.DaylightSavingsActive, baValue.Get(11));
            Value.SetFlag(CurrentDiagnosticsValues.ValveError, baValue.Get(12));
            Value.SetFlag(CurrentDiagnosticsValues.Sync, baValue.Get(13));
            Value.SetFlag(CurrentDiagnosticsValues.ValveCloseWithLeak, baValue.Get(14));
            Value.SetFlag(CurrentDiagnosticsValues.Reserved3, baValue.Get(15));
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

            if (Value.GetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed))
                sbValue.AppendWithSeparator("ClockSynchronizationFailed", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete))
                sbValue.AppendWithSeparator("MetrologicalEventLogComplete", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent))
                sbValue.AppendWithSeparator("MetrologicalEventLogEqualOrMoreThan90Percent", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.MeasurementAlgorithmInError))
                sbValue.AppendWithSeparator("MeasurementAlgorithmInError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError))
                sbValue.AppendWithSeparator("GenericFailureOrSevereSoftwareError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.OverOrReverseFlow))
                sbValue.AppendWithSeparator("OverOrReverseFlow", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.MemoryError))
                sbValue.AppendWithSeparator("MemoryError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent))
                sbValue.AppendWithSeparator("BatteryLevelLessThan10Percent", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical))
                sbValue.AppendWithSeparator("BatteryLevelCritical", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.TamperingDetected))
                sbValue.AppendWithSeparator("TamperingDetected", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.ValveError))
                sbValue.AppendWithSeparator("ValveError", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}