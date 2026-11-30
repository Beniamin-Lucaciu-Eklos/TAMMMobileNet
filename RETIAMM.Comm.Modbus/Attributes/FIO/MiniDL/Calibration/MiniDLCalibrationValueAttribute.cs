using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Calibration
{
    public class MiniDLCalibrationValueAttribute : ModbusFloatAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCalibrationValueAttribute(IDevice device)
            : base(248, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalibrationValueAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<float> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.CalibrationValue;
        }

        protected override IDeviceValue<float> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.CalibrationValue;
        }
    }
}