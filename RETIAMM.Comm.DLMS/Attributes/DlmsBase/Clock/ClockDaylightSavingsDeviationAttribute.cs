using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsDeviationAttribute : DLMSSByteAttribute
    {
        public ClockDaylightSavingsDeviationAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeZoneInfo.AdjustmentRule ar = valuesForWriting.TimeZone.Value.ToTimeZoneInfo().GetAdjustmentRuleFromDate(DateTime.Now);
            sbyte value = ar != null ? Convert.ToSByte(ar.DaylightDelta.TotalMinutes) : (sbyte)0;

            SetValue(value);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(Value, false);
        }

        public override bool IsValid { get { return ValueException == null && Value > -119 && Value < 121; } }
    }
}
