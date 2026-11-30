using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;

namespace RETIAMM.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLLogSlave5EraseMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLogSlave5EraseMethod(IDevice device)
            : base(205, ModbusSlaves.Slave5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLogSlave5EraseMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue((ushort)MiniDLCommandValues.LogErase);
        }
    }
}
