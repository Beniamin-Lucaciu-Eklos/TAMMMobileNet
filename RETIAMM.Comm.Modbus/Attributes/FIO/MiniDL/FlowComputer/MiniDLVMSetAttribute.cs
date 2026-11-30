using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLVMSetAttribute : ModbusIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLVMSetAttribute(IDevice device)
            : base(296, ModbusSlaves.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLVMSetAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<int> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.FlowComputer.VolumesVMSet;
        }

        protected override IDeviceValue<int> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.FlowComputer.VolumesVMSet;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            //intentionally avoid reconciliation
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //intentionally avoid reconciliation
        }
    }
}