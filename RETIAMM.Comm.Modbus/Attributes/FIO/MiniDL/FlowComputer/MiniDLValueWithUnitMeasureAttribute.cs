using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public abstract class MiniDLValueWithUnitMeasureAttribute : ModbusAttribute<MiniDLFlowComputer>
    {
        protected MiniDLFlowComputer _flowComputer;

        public MiniDLValueWithUnitMeasureAttribute(ushort address, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(address, 3, ModbusSlaves.Slave8, device, microOpeParam, modelParams)
        {
            _flowComputer = new MiniDLFlowComputer();
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            _flowComputer.Value = BitConverter.ToSingle(new byte[] { byValue[2], byValue[3], byValue[0], byValue[1] }, 0);
            _flowComputer.UnitMeasure = BitConverter.ToUInt16(byValue, 4).GetUnitMeasureFrom();
        }

        public override MiniDLFlowComputer Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.ByteArray; } }
    }
}