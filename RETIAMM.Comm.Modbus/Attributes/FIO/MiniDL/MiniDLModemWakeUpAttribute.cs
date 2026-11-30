using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using System.Globalization;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLModemWakeUpAttribute : ModbusAttribute<TimeSpan>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLModemWakeUpAttribute(IDevice device)
            : base(236, 1, ModbusSlaves.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLModemWakeUpAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            string[] content = ((System.Collections.IEnumerable)value)
                            .Cast<object>()
                            .Select(x => x.ToString())
                            .ToArray();

            short hours = short.Parse(content[0], CultureInfo.InvariantCulture);
            short minutes = short.Parse(content[1], CultureInfo.InvariantCulture);

            Value = new TimeSpan(hours, minutes, 0);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.AwakeningTime1.IsValid && valuesForWriting.AwakeningTime1.Value != null ? (TimeSpan)valuesForWriting.AwakeningTime1.Value : TimeSpan.Zero);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Time; } }

        public override TimeSpan Value { get; protected set; }
    }
}