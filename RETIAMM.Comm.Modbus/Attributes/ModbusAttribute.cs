using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes
{
    public abstract class ModbusAttribute<T> : ModbusFieldBase<T>
    {
        private bool _canRead;

        public ModbusAttribute(ushort address, ushort count, IDevice device, params ModelParam[] modelParams)
            : this(address, count, ModbusSlaves.Slave1, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : this(address, count, ModbusSlaves.Slave1, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlaves slave, IDevice device, params ModelParam[] modelParams)
            : this(address, count, slave, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : this(address, count, slave, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlaves slave, bool canRead, IDevice device, params ModelParam[] modelParams)
            : base(address, count, slave, device, MicroOperationParam.Unassigned, modelParams)
        {
            _canRead = canRead;
        }

        public ModbusAttribute(ushort address, ushort count, ModbusSlaves slave, bool canRead, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, device, microOpeParam, modelParams)
        {
            _canRead = canRead;
        }

        public override bool CanRead { get { return _canRead; } }

        protected virtual IDeviceValue<T> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return null;
        }

        protected virtual IDeviceValue<T> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return null;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            DeviceValueForReading(valuesForReading).With(x => x.SetValue(Value, ValueException));
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (DeviceValueForWriting(valuesForWriting) != null)
                SetValue(DeviceValueForWriting(valuesForWriting).Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (DeviceValueForReading(valuesForReading) != null && DeviceValueForWriting(valuesForWriting) != null)
                DeviceValueForReading(valuesForReading).SetValue(DeviceValueForWriting(valuesForWriting).Value, DeviceValueForWriting(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            DeviceValueForReading(valuesForReading).With(x => x.Invalidate(exInvalidate));
        }
    }
}
