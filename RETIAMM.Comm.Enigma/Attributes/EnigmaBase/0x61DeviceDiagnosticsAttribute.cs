using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Enigma.Types;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class DeviceDiagnosticsAttribute : EnigmaFieldBase<DiagnosticsStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.ENIGMA_NEXT,
            ModelParam.ENIGMA_DRONE_KOMPACT,
        };

        public DeviceDiagnosticsAttribute()
            : this(null)
        {
        }

        public DeviceDiagnosticsAttribute(IDevice device)
            : base(0x61, DeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DiagnosticsStructure();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceDiagnosticsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            var enigmaForReading = valuesForReading.Enigma;

            DoSafe(() => valuesForReading.Status.SetValue(ExtractDeviceStatus(), ValueException),
                   ex => valuesForReading.Status.Invalidate(ex));

            DoSafe(() => valuesForReading.CurrentDiagnostics.SetValue(ExtractDiagnosticsFlags(), ValueException),
                ex => valuesForReading.CurrentDiagnostics.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => dkValues.CumulativeDiagnosticsForCurrentMetrologicalDay.SetValue(ExtractDiagnosticsFlags(QCumulativeDiagnosticsForCurrentMetrologicalDay.Value), ValueException),
            //        ex => dkValues.CumulativeDiagnosticsForCurrentMetrologicalDay.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => dkValues.ExecLastID.SetValue(QExecLastID.Value, ValueException),
            //        ex => dkValues.ExecLastID.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => dkValues.LastPostCardReason.SetValue(EnigmaParseHelper.ToPostCardReasonValues(QLastPostCardReason.Value), ValueException),
            //        ex => dkValues.LastPostCardReason.Invalidate(ex));

            DoSafe(() => enigmaForReading.BatteryPercent.SetValue(ExtractBatteryPercent(), ValueException),
                ex => enigmaForReading.BatteryPercent.Invalidate(ex));
        }

        private DeviceStatus ExtractDeviceStatus()
        {
            byte content = Value.QDeviceStatus.Value;

            if (content == 0x0)
                return DeviceStatus.NotConfigured;
            else if (content == 0x1)
                return DeviceStatus.Normal;
            else if (content == 0x2)
                return DeviceStatus.Maintenance;
            else
                return DeviceStatus.InError;
        }

        private int ExtractBatteryPercent()
        {
            int remainingBatteryStatus = 100 - Value.QBatteryPercent.Value;
            return remainingBatteryStatus;
        }

        private CurrentDiagnosticsFlags ExtractDiagnosticsFlags()
        {
            CurrentDiagnosticsFlags flags = new CurrentDiagnosticsFlags();

            ushort content = Value.QCurrentDeviceDiagnostics.Value;

            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH1_DC, (content & (1 << 0)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH2_DC, (content & (1 << 1)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH3_DC, (content & (1 << 2)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH4_DC, (content & (1 << 3)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH1_AC, (content & (1 << 4)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH2_AC, (content & (1 << 5)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH3_AC, (content & (1 << 6)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH4_AC, (content & (1 << 7)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH_OFF, (content & (1 << 8)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_CH_FREQ, (content & (1 << 9)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_DIAGNOSTICS, (content & (1 << 10)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_BATTERY, (content & (1 << 11)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_EXT_POWERLINE, (content & (1 << 12)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_PERMANENT_DATA, (content & (1 << 13)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.HARDWARE_FAILURE, (content & (1 << 14)) != 0);
            flags.SetFlag(CurrentDiagnosticsValues.ALARM_16, (content & (1 << 15)) != 0);

            return flags;
        }

        public override DiagnosticsStructure Value { get; protected set; }
    }
}