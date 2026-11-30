using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Communication
{
    public class MiniDLPeriodicStrategyDelayBetweenCallRetriesAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLPeriodicStrategyDelayBetweenCallRetriesAttribute(IDevice device)
            : base(239, ModbusSlaves.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLPeriodicStrategyDelayBetweenCallRetriesAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<ushort> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds;
        }

        protected override IDeviceValue<ushort> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds;
        }
    }
}
