using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public class MiniDLDigitalOutput1CommandLengthAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput1CommandLengthAttribute(IDevice device)
            : base(235, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput1CommandLengthAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<ushort> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.CommandLength;
        }

        protected override IDeviceValue<ushort> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.CommandLength;
        }
    }

    public class MiniDLDigitalOutput2CommandLengthAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutput2CommandLengthAttribute(IDevice device)
            : base(244, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput2CommandLengthAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
        protected override IDeviceValue<ushort> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.CommandLength;
        }

        protected override IDeviceValue<ushort> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.CommandLength;
        }
    }
}