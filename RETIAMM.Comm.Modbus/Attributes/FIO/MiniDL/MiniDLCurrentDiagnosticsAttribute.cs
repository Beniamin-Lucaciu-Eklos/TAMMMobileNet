using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLCurrentDiagnosticsAttribute : ModbusAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCurrentDiagnosticsAttribute(IDevice device)
            : this(226, 4, device)
        {
        }

        public MiniDLCurrentDiagnosticsAttribute(ushort address, ushort count, IDevice device)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            this.Value = new CurrentDiagnosticsFlags();
        }
        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCurrentDiagnosticsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = new CurrentDiagnosticsFlags();

            MiniDLCurrentDiagnosticsFlags diag = (MiniDLCurrentDiagnosticsFlags)(int)value;

            this.Value.SetFlag(CurrentDiagnosticsValues.DigitalInput1Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput1Status));
            this.Value.SetFlag(CurrentDiagnosticsValues.DigitalInput2Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput2Status));
            this.Value.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.GeneralAlarm));
            this.Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.BatteryLevelCritical));
            this.Value.SetFlag(CurrentDiagnosticsValues.AlarmSensor1, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor1));
            this.Value.SetFlag(CurrentDiagnosticsValues.AlarmSensor2, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor2));
            this.Value.SetFlag(CurrentDiagnosticsValues.RTCError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.RTCError));
            this.Value.SetFlag(CurrentDiagnosticsValues.AlarmLogged, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmLogged));
            this.Value.SetFlag(CurrentDiagnosticsValues.CommunicationError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.CommunicationError));
            this.Value.SetFlag(CurrentDiagnosticsValues.ConversionError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.ConversionError));
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Long; } }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //nothing to do here
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }
    }
}