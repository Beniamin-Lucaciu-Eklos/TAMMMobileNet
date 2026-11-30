using System;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLQBAttribute : MiniDLValueWithUnitMeasureAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLQBAttribute(IDevice device)
            : base(278, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLQBAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.QB.SetValue(_flowComputer.Value);
            valuesForReading.QB.UnitMeasure = _flowComputer.UnitMeasure;
            valuesForReading.QB.SetValueExceptionIfNeeded(ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.QB.Invalidate();
        }
    }
}