using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes
{
    public abstract class ModbusNumericAttribute<T> : ModbusAttribute<T> where T : struct
    {
        public ModbusNumericAttribute(ushort address, ushort count, IDevice device, params ModelParam[] modelParams)
            : base(address, count, ModbusSlaves.Slave1, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusNumericAttribute(ushort address, ushort count, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, ModbusSlaves.Slave1, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusNumericAttribute(ushort address, ushort count, ModbusSlaves slave, IDevice device, params ModelParam[] modelParams)
            : base(address, count, slave, true, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusNumericAttribute(ushort address, ushort count, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, true, device, microOpeParam, modelParams)
        {
        }

        public ModbusNumericAttribute(ushort address, ushort count, ModbusSlaves slave, bool canRead, IDevice device, params ModelParam[] modelParams)
            : base(address, count, slave, canRead, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public ModbusNumericAttribute(ushort address, ushort count, ModbusSlaves slave, bool canRead, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, canRead, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (T)value;
        }

        public override T Value { get; protected set; }

        public override abstract ModbusRegisterType RegisterType { get; }
    }

    public class ModbusShortAttribute : ModbusNumericAttribute<short>
    {
        public ModbusShortAttribute(ushort address, ushort count, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, count, slave, true, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (short)value;
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Int; } }
    }

    public class ModbusUShortAttribute : ModbusNumericAttribute<ushort>
    {
        public ModbusUShortAttribute(ushort address, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, 1, slave, true, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (ushort)value;
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class ModbusFloatAttribute : ModbusNumericAttribute<float>
    {
        public ModbusFloatAttribute(ushort address, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, 2, slave, device, microOpeParam, modelParams)
        {
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Float; } }
    }

    public class ModbusIntAttribute : ModbusNumericAttribute<int>
    {
        public ModbusIntAttribute(ushort address, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, 2, slave, true, device, microOpeParam, modelParams)
        {
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Long; } }
    }

    public class ModbusUIntAttribute : ModbusNumericAttribute<uint>
    {
        public ModbusUIntAttribute(ushort address, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, 2, slave, true, device, microOpeParam, modelParams)
        {
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.ULong; } }
    }
}
