using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer
{
    public class MiniDLCOCurrentlyUsedAttribute : MiniDLValueWithUnitMeasureAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLCOCurrentlyUsedAttribute(IDevice device)
            : base(224, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCOCurrentlyUsedAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.AnalysisData.CO.SetValue(_flowComputer.Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.AnalysisData.CO.Invalidate();
        }
    }

    public class MiniDLCOModificationAreaAttribute : ModbusFloatAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIEVCD };

        public MiniDLCOModificationAreaAttribute(IDevice device)
            : base(322, ModbusSlaves.Slave8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCOModificationAreaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<float> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.AnalysisData.CO;
        }

        protected override IDeviceValue<float> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.AnalysisData.CO;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //intentionally avoid reconciliation
        }
    }
}