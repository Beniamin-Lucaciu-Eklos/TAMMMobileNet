using System;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLVEAttribute : MiniDLValueWithUnitMeasureAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLVEAttribute(IDevice device)
            : base(290, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLVEAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VE.SetValue(_flowComputer.Value);
            valuesForReading.VE.UnitMeasure = _flowComputer.UnitMeasure;
            valuesForReading.VE.SetValueExceptionIfNeeded(ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VE.Invalidate();
        }
    }
}