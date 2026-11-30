using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Calibration
{
    public class MiniDLCalibrationSensorAttribute : ModbusAttribute<MiniDLSensors>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCalibrationSensorAttribute(IDevice device)
            : base(250, 1, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalibrationSensorAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLSensors)value;
        }

        protected override IDeviceValue<MiniDLSensors> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.CalibrationSensor;
        }

        protected override IDeviceValue<MiniDLSensors> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.CalibrationSensor;
        }

        public override MiniDLSensors Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}