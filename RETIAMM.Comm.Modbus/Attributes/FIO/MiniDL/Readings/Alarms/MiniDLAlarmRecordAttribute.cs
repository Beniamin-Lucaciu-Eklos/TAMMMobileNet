using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Alarms;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Alarms
{
    public class MiniDLAlarmRecordAttribute : MiniDLAlarmOrEventRecordAttribute<MiniDLAlarm>
    {
        public MiniDLAlarmRecordAttribute(ushort address, IDevice device)
            : base(address, ModbusSlaves.Slave6, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLAlarmRecordAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.AlarmRecord; } }
    }
}