using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute : ModbusIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        private CurrentDiagnosticsFlags _diagnosticsFlags;

        public MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute(ushort address, IDevice device)
            : base(address, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _diagnosticsFlags = new CurrentDiagnosticsFlags();
        }

        protected new abstract IDeviceValue<CurrentDiagnosticsFlags> DeviceValueForReading(IDeviceValues valuesForReading);

        protected new abstract IDeviceValue<CurrentDiagnosticsFlags> DeviceValueForWriting(IDeviceValues valuesForWriting);

        protected override void OnAcquireValue(object value)
        {
            MiniDLCurrentDiagnosticsFlags diag = (MiniDLCurrentDiagnosticsFlags)(int)value;
            _diagnosticsFlags.Clear();

            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput1Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput1Status));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput2Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput2Status));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.BatteryLevelCritical));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.GeneralAlarm));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor1, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor1));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor2, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor2));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.RTCError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.RTCError));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmLogged, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmLogged));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.CommunicationError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.CommunicationError));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ConversionError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.ConversionError));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            DeviceValueForReading(valuesForReading).SetValue(_diagnosticsFlags.Clone(), ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            int value = 0;

            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.DigitalInput1Status) ? 1 << 0 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.DigitalInput2Status) ? 1 << 1 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical) ? 1 << 2 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.GeneralAlarm) ? 1 << 3 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor1) ? 1 << 4 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor2) ? 1 << 5 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.RTCError) ? 1 << 6 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.AlarmLogged) ? 1 << 7 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.CommunicationError) ? 1 << 8 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValues.ConversionError) ? 1 << 9 : 0;

            SetValue(value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DeviceValueForReading(valuesForReading).SetValue(DeviceValueForWriting(valuesForWriting).Value, DeviceValueForWriting(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            DeviceValueForReading(valuesForReading).Invalidate(exInvalidate);
        }
    }

    public class MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute : MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute
    {
        public MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute(IDevice device)
            : base(237, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<CurrentDiagnosticsFlags> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.DiagnosticsFlags;
        }

        protected override IDeviceValue<CurrentDiagnosticsFlags> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.DiagnosticsFlags;
        }
    }

    public class MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute : MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute
    {
        public MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute(IDevice device)
            : base(246, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<CurrentDiagnosticsFlags> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.DiagnosticsFlags;
        }

        protected override IDeviceValue<CurrentDiagnosticsFlags> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.DiagnosticsFlags;
        }
    }
}