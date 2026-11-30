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
    public abstract class InstantaneousActivePowerImportBaseAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.INSTANTANEOUS_ACTIVE_POWER_IMPORT };

        protected abstract UnitMeasures GetUnitMeasure();
        protected abstract void ApplyConversionIfNeeded(IDeviceValue<double> deviceValue);

        public InstantaneousActivePowerImportBaseAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousActivePowerImport.SetValue(Value, ValueException);
            valuesForReading.InstantaneousActivePowerImport.UnitMeasure = GetUnitMeasure();
            ApplyConversionIfNeeded(valuesForReading.InstantaneousActivePowerImport);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousActivePowerImport.Invalidate(exInvalidate);
        }
    }
}