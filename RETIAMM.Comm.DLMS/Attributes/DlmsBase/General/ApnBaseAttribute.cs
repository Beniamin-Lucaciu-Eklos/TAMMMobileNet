using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class ApnBaseAttribute : DLMSOctetStringAttribute
    {
        public ApnBaseAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Apn.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Apn.SetValue(this.Value, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Apn.SetValue(valuesForWriting.Apn.Value, valuesForWriting.Apn.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Apn.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.Apn.Value;
        }
    }
}