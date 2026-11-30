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
    public abstract class MaxDemandActivePowerExportTotBaseAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MAX_DEMAND_ACTIVE_POWER_EXPORT_TOT };

        protected abstract UnitMeasures GetUnitMeasure();
        protected abstract void ApplyConversionIfNeeded(IDeviceValue<double> deviceValue);

        public MaxDemandActivePowerExportTotBaseAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MaximumDemandActivePowerExport.SetValue(Value, ValueException);
            valuesForReading.MaximumDemandActivePowerExport.UnitMeasure = GetUnitMeasure();
            ApplyConversionIfNeeded(valuesForReading.MaximumDemandActivePowerExport);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MaximumDemandActivePowerExport.Invalidate(exInvalidate);
        }
    }
}