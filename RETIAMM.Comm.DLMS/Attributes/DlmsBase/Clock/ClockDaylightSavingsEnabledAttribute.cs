using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsEnabledAttribute : DLMSBoolAttribute
    {
        public ClockDaylightSavingsEnabledAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.DaylightSavingsEnabled.Value && valuesForWriting.TimeZone.Value.SupportsDLS());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(this.Value, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(valuesForWriting.DaylightSavingsEnabled.Value, valuesForWriting.DaylightSavingsEnabled.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.DaylightSavingsEnabled.Value);
        }
    }
}