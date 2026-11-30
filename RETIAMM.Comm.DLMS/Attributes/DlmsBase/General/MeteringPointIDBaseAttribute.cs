using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class MeteringPointIDBaseAttribute : DLMSStringAttribute
    {
        public int MaxLength = 14;

        public MeteringPointIDBaseAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public abstract override DLMS.TypedValue TypedValue { get; }

        protected override void OnAcquireValue(object value)
        {
            Value = ParseStringOrByteValue(value).RemoveNullTerminator();

            if (!Value.IsNullOrEmpty())
                Value = Value.Trim().PadLeft(MaxLength, '0');
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.MeteringPointID.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MeteringPointID.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MeteringPointID.SetValue(valuesForWriting.MeteringPointID.Value, valuesForWriting.MeteringPointID.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MeteringPointID.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return Value;
        }
    }
}