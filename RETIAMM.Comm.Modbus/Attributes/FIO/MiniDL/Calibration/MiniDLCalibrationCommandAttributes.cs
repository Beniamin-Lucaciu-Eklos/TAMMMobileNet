using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Calibration
{
    public abstract class MiniDLCalibrationCommandAttribute : ModbusAttribute<MiniDLCalibrationCommand>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        private MiniDLCalibrationCommand _calibrationCommand;

        public MiniDLCalibrationCommandAttribute(IDevice device, MiniDLCalibrationCommand calibrationCommand)
            : base(251, 1, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _calibrationCommand = calibrationCommand;
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLCalibrationCommand)value;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(_calibrationCommand);
        }

        public override MiniDLCalibrationCommand Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLCalibrationStartCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationStartCommandAttribute(IDevice device)
            : base (device, MiniDLCalibrationCommand.StartCalibration)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalibrationStartCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationFirstPointCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationFirstPointCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.SetZeroScaleFirstPoint)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalibrationFirstPointCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationSecondPointCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationSecondPointCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.SetFullScaleSecondPoint)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalibrationSecondPointCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationSaveCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationSaveCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.EndCalibrationAndSave)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalibrationSaveCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLCalibrationCancelCommandAttribute : MiniDLCalibrationCommandAttribute
    {
        public MiniDLCalibrationCancelCommandAttribute(IDevice device)
            : base(device, MiniDLCalibrationCommand.EndCalibrationAndCancel)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalibrationCancelCommandAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}