using System;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Modbus.Methods.FIO.MiniDL
{
    public abstract class MiniDLMasterCommandMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLMasterCommandMethod(IDevice device)
            : base(251, ModbusSlaves.Slave1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
    }
}
