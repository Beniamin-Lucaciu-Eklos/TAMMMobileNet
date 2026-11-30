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
    public class MiniDLStartOfConventionalDayAttribute : ModbusAttribute<TimeSpan>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLStartOfConventionalDayAttribute(IDevice device)
            : base(244, 1, ModbusSlaves.Slave1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLStartOfConventionalDayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            short hours = Convert.ToInt16(value, CultureInfo.InvariantCulture);
            Value = new TimeSpan(hours, 0, 0);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeSpan hh = (valuesForWriting.StartOfConventionalGasDay.Value != null ? (TimeSpan)valuesForWriting.StartOfConventionalGasDay.Value : TimeSpan.Zero);
            SetValue(hh);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(valuesForWriting.StartOfConventionalGasDay.Value, valuesForWriting.StartOfConventionalGasDay.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Hour; } }

        public override TimeSpan Value { get; protected set; }
    }
}