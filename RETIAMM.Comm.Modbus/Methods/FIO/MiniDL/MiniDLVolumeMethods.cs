using System;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL;

namespace RETIAMM.Comm.Modbus.Methods.FIO.MiniDL
{
    public abstract class MiniDLVolumeBaseMethod : ModbusFIOCommandWithResultBaseMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLVolumeBaseMethod(IDevice device)
            : base(298, ModbusSlaves.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
    }

    public class MiniDLApplyVMSetMethod : MiniDLVolumeBaseMethod
    {
        private IDeviceValues _valuesForReading;
        private IDeviceValues _valuesForWriting;

        public MiniDLApplyVMSetMethod(IDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLApplyVMSetMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            const ushort setVMToVMSetCommandID = 5;
            SetValue(setVMToVMSetCommandID);
            _valuesForReading = valuesForReading;
            _valuesForWriting = valuesForWriting;
        }

        public override void CheckResult()
        {
            try
            {
                base.CheckResult();

                _valuesForReading.MiniDL.FlowComputer.VolumesVMSet.SetValue(_valuesForWriting.MiniDL.FlowComputer.VolumesVMSet.Value, _valuesForWriting.MiniDL.FlowComputer.VolumesVMSet.ValueException);
                _valuesForReading.VM.SetValue(_valuesForWriting.VM.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

    public class MiniDLClearVBMethod : MiniDLVolumeBaseMethod
    {
        public MiniDLClearVBMethod(IDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLClearVBMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            const ushort clearVBCommandID = 6;
            SetValue(clearVBCommandID);
        }
    }

    public class MiniDLClearVErrAndVBEMethod : MiniDLVolumeBaseMethod
    {
        public MiniDLClearVErrAndVBEMethod(IDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLClearVErrAndVBEMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            const ushort clearVBErrAndVBECommandID = 7;
            SetValue(clearVBErrAndVBECommandID);
        }
    }
}