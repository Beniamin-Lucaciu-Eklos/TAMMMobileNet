using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public class MiniDLDigitalOutput1CommandPeriodAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput1CommandPeriodAttribute(IDevice device)
                : base(236, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput1CommandPeriodAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<ushort> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.CommandPeriod;
        }

        protected override IDeviceValue<ushort> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.CommandPeriod;
        }
    }

    public class MiniDLDigitalOutput2CommandPeriodAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput2CommandPeriodAttribute(IDevice device)
                : base(245, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput2CommandPeriodAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<ushort> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.CommandPeriod;
        }

        protected override IDeviceValue<ushort> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.CommandPeriod;
        }
    }
}