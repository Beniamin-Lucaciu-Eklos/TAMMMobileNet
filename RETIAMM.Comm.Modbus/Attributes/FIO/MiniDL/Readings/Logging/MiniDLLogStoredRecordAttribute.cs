using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLLogStoredRecordAttribute : ModbusNumericAttribute<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLogStoredRecordAttribute(ModbusSlaves slave, IDevice device)
            : this(204, 1, slave, device)
        {
        }

        public MiniDLLogStoredRecordAttribute(ushort address, ushort count, ModbusSlaves slave, IDevice device)
            : base(address, count, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLogStoredRecordAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}
