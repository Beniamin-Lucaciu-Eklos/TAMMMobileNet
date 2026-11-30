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
    public abstract class ReactiveEnergyQIVTotBaseAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.REACTIVE_ENERGY_QIV_TOT };

        protected abstract UnitMeasures GetUnitMeasure();
        protected abstract void ApplyConversionIfNeeded(IDeviceValue<double> deviceValue);

        public ReactiveEnergyQIVTotBaseAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ReactiveEnergyQIV.SetValue(Value, ValueException);
            valuesForReading.ReactiveEnergyQIV.UnitMeasure = GetUnitMeasure();
            ApplyConversionIfNeeded(valuesForReading.ReactiveEnergyQIV);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ReactiveEnergyQIV.Invalidate(exInvalidate);
        }
    }
}