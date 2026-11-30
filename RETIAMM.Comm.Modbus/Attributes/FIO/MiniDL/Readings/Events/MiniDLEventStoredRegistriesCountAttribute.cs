using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Events
{
    public class MiniDLEventStoredRegistriesCountAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLEventStoredRegistriesCountAttribute(IDevice device)
            : base(206, ModbusSlaves.Slave7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLEventStoredRegistriesCountAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
