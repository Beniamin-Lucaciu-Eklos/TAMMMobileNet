using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Alarms
{
    public class MiniDLAlarmStoredRegistriesCountAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLAlarmStoredRegistriesCountAttribute(IDevice device)
            : base(206, ModbusSlaves.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLAlarmStoredRegistriesCountAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
