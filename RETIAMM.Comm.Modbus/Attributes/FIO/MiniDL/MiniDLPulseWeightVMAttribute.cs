using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLPulseWeightVMAttribute : ModbusFloatAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLPulseWeightVMAttribute(IDevice device)
            : base(225, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public MiniDLPulseWeightVMAttribute(ushort address, ModbusSlaves slave, IDevice device)
            : base(address, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLPulseWeightVMAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PulseWeightVM.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PulseWeightVM.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.PulseWeightVM.ValueToString(false);
            return descriptiveValue;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PulseWeightVM.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PulseWeightVM.SetValue(valuesForWriting.PulseWeightVM.Value, valuesForWriting.PulseWeightVM.ValueException);
        }
    }
}
