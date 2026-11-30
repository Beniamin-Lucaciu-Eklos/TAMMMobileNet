using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class CurrentDiagnosticsForUniTSAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CURRENT_DIAGNOSTIC;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CURRENT_DIAGNOSTIC };

        public CurrentDiagnosticsForUniTSAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForUniTSAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort content = (ushort)value;

            this.Value = new CurrentDiagnosticsFlags();

            this.Value.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, (content & (1 << 0)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, (content & (1 << 1)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent, (content & (1 << 2)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MeasurementAlgorithmInError, (content & (1 << 3)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError, (content & (1 << 4)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.OverOrReverseFlow, (content & (1 << 5)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MemoryError, (content & (1 << 6)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.CopyOfLeastSignificantBitOfUNITSDeviceStatus, (content & (1 << 7)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent, (content & (1 << 8)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, (content & (1 << 9)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.TamperingDetected, (content & (1 << 10)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.DaylightSavingsActive, (content & (1 << 11)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.ValveError, (content & (1 << 12)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.Sync, (content & (1 << 13)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.ValveCloseWithLeak, (content & (1 << 14)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.Reserved3, (content & (1 << 15)) != 0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(this.Value);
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

            if (Value.GetFlag(CurrentDiagnosticsValues.Sync))
                sbValue.AppendWithSeparator("SyncInProgress", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValues.ValveCloseWithLeak))
                sbValue.AppendWithSeparator("ValveCloseWithLeak", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}