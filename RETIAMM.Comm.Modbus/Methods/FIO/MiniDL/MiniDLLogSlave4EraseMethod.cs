using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;

namespace RETIAMM.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLLogSlave4EraseMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLogSlave4EraseMethod(IDevice device)
            : base(205, ModbusSlaves.Slave4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLogSlave4EraseMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue((ushort)MiniDLCommandValues.LogErase);
        }
    }
}