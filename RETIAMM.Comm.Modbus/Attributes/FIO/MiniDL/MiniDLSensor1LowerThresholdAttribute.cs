using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLSensor1LowerThresholdAttribute : ModbusNumericAttribute<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLSensor1LowerThresholdAttribute(IDevice device)
            : base(211, 2, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLSensor1LowerThresholdAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (float)value;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.MiniDL.Sensor1LowerThreshold.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.Sensor1LowerThreshold.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MiniDL.Sensor1LowerThreshold.SetValue(valuesForWriting.MiniDL.Sensor1LowerThreshold.Value, valuesForWriting.MiniDL.Sensor1LowerThreshold.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.Sensor1LowerThreshold.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Float; } }
    }
}