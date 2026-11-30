using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class MetrologicalLogBookEntriesInUseAttribute : CtrFieldBase<uint?>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE };

        public MetrologicalLogBookEntriesInUseAttribute(IDevice device)
            : base(CTRObj.NEM, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogBookEntriesInUseAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = ((TerminaleExtraInfo)sr.InternalInfo).NEM;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.MetrologicalEventLogBookEntriesInUse.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogBookEntriesInUse.SetValue(Value.Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MetrologicalEventLogBookEntriesInUse.SetValue(valuesForWriting.MetrologicalEventLogBookEntriesInUse.Value,
                valuesForWriting.MetrologicalEventLogBookEntriesInUse.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogBookEntriesInUse.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.MetrologicalEventLogBookEntriesInUse.ValueToString(false);
            return descriptiveValue;
        }

        public override uint? Value { get; protected set; }
    }
}