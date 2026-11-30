using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Events
{
    public class MiniDLEventRecordAttribute : MiniDLAlarmOrEventRecordAttribute<MiniDLEvent>
    {
        public MiniDLEventRecordAttribute(ushort address, IDevice device)
            : base(address, ModbusSlaves.Slave7, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLEventRecordAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.EventRecord; } }
    }
}