using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class ReactiveEnergyQIITotBaseAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.REACTIVE_ENERGY_QII_TOT };

        protected abstract UnitMeasures GetUnitMeasure();
        protected abstract void ApplyConversionIfNeeded(IDeviceValue<double> deviceValue);

        public ReactiveEnergyQIITotBaseAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ReactiveEnergyQII.SetValue(Value, ValueException);
            valuesForReading.ReactiveEnergyQII.UnitMeasure = GetUnitMeasure();
            ApplyConversionIfNeeded(valuesForReading.ReactiveEnergyQII);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ReactiveEnergyQII.Invalidate(exInvalidate);
        }
    }
}