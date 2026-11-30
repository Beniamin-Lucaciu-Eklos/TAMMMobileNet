using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = RETIAMM.Resources.Comm.Resources;
using RETIAMM.Comm.Modbus.Attributes;
using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Comm.Modbus.Types.FIO;

namespace RETIAMM.Comm.Modbus.Methods.FIO
{
    public abstract class ModbusFIOCommandWithResultBaseMethod : ModbusUShortAttribute, IModbusFIOCommandResultEvaluator
    {
        public ModbusFIOCommandWithResultBaseMethod(ushort address, ModbusSlaves slave, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, slave, device, microOpeParam, modelParams)
        {
        }

        public virtual void CheckResult()
        {
            switch (Value)
            {
                case 0:
                    break;

                case 2:
                    throw new InvalidOperationException(CommResources.ModbusFIOCommandNotAcknowledged);

                default:
                    throw new InvalidOperationException(CommResources.ModbusFIOUnknownCommand);
            }
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.CommandWithResult; } }
    }
}