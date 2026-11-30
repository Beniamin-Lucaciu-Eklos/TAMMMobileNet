using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputsPrescalerBaseAttribute : ModbusAttribute<MiniDLDigitalOutputPrescalers>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputsPrescalerBaseAttribute(ushort address, IDevice device)
            : base(address, 1, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputPrescalers)value;
        }

        public override MiniDLDigitalOutputPrescalers Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1PrescalerAttribute : MiniDLDigitalOutputsPrescalerBaseAttribute
    {
        public MiniDLDigitalOutput1PrescalerAttribute(IDevice device)
            : base(232, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput1PrescalerAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputPrescalers> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.Prescaler;
        }

        protected override IDeviceValue<MiniDLDigitalOutputPrescalers> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.Prescaler;
        }
    }

    public class MiniDLDigitalOutput2PrescalerAttribute : MiniDLDigitalOutputsPrescalerBaseAttribute
    {
        public MiniDLDigitalOutput2PrescalerAttribute(IDevice device)
            : base(241, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput2PrescalerAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputPrescalers> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.Prescaler;
        }

        protected override IDeviceValue<MiniDLDigitalOutputPrescalers> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.Prescaler;
        }
    }
}