using System;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;
using System.Globalization;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLVMAttribute : MiniDLValueWithUnitMeasureAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLVMAttribute(IDevice device)
            : base(287, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLVMAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VM.SetValue(_flowComputer.Value);
            valuesForReading.VM.UnitMeasure = _flowComputer.UnitMeasure;
            valuesForReading.VM.SetValueExceptionIfNeeded(ValueException);

            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.SetValue(Convert.ToInt32(_flowComputer.Value, CultureInfo.InvariantCulture));
            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.UnitMeasure = _flowComputer.UnitMeasure;
            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.SetValueExceptionIfNeeded(ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VM.Invalidate();
            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.Invalidate();
        }
    }
}