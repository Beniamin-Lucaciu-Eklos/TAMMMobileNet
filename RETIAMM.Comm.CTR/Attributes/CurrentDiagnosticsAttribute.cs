using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class CurrentDiagnosticsAttribute : CtrFieldBase<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CURRENT_DIAGNOSTIC };

        public CurrentDiagnosticsAttribute(IDevice device)
            : base(CTRObj.DiagCorrente, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort? content;

            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            switch (Device.Model.ProtocolVersion)
            {
                case Contracts.Comm.Layers.ProtocolVersions.CTR_V8_CPL:
                    CPLExtraInfo cplei = (CPLExtraInfo)sr.InternalInfo;
                    content = cplei.customCplData.diagnosticaCorrente;
                    break;

                default:
                    TerminaleExtraInfo tei = (TerminaleExtraInfo)sr.InternalInfo;
                    content = tei.DiagCorrente;
                    break;
            }

            this.Value = new CurrentDiagnosticsFlags();

            this.Value.SetFlag(CurrentDiagnosticsValues.PowerMainPowerOutage, (content & PowerMainPowerOutage) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, (content & BatteryLevelCritical) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent, (content & MetrologicalEventLogEqualOrMoreThan90Percent) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, (content & GeneralAlarm) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.NoConnectionWithConverter, (content & NoConnectionWithConverter) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, (content & MetrologicalEventLogComplete) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MisalignedClock, (content & MisalignedClock) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.ConverterAlarm, (content & ConverterAlarm) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.TempOutOfRange, (content & TempOutOfRange) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.PressureOutOfRange, (content & PressureOutOfRange) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.FlowOutOfRange, (content & FlowOutOfRange) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.ValveErrorClosing, (content & ValveErrorClosing) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.ValveErrorOpening, (content & ValveErrorOpening) != 0);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.CurrentDiagnostics.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CurrentDiagnostics.SetValue(valuesForWriting.CurrentDiagnostics.Value, valuesForWriting.CurrentDiagnostics.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.CurrentDiagnostics.ValueToString(false);
            return descriptiveValue;
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }

        private const ushort PowerMainPowerOutage = (ushort)(1 << 0);
        private const ushort BatteryLevelCritical = (ushort)(1 << 1);
        private const ushort MetrologicalEventLogEqualOrMoreThan90Percent = (ushort)(1 << 2);
        private const ushort GeneralAlarm = (ushort)(1 << 3);
        private const ushort NoConnectionWithConverter = (ushort)(1 << 4);
        private const ushort MetrologicalEventLogComplete = (ushort)(1 << 5);
        private const ushort MisalignedClock = (ushort)(1 << 6);
        private const ushort ConverterAlarm = (ushort)(1 << 7);
        private const ushort TempOutOfRange = (ushort)(1 << 8);
        private const ushort PressureOutOfRange = (ushort)(1 << 9);
        private const ushort FlowOutOfRange = (ushort)(1 << 10);
        private const ushort ValveErrorClosing = (ushort)(1 << 11);
        private const ushort ValveErrorOpening = (ushort)(1 << 12);
    }
}