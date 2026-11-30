using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Devices.Readings.Events;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class MetrologicalLogBookAttribute : CtrFieldBase<List<MeterEvent>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.METROLOGICAL_LOGBOOK };

        public MetrologicalLogBookAttribute(IDevice device)
            : base(CTRObj.Eventi, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            // TODO? PacketBuilder.buildEventSimbolicPacket(), modelParam);
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogBookAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = value as StrategyResult;
            this.Value = sr.Eventi;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            CtrDownloadedMeterEvents events = new CtrDownloadedMeterEvents(DateTime.Now, Value);
            valuesForReading.CtrMetrologicalEvents.SetValue(events, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CtrMetrologicalEvents.Invalidate(exInvalidate);
        }

        public override CTRPacket FetchNextPacketForReading()
        {
            if (!_packetsForReading.WasFilled)
                _packetsForReading.Enqueue(PacketBuilder.BuildEventSymbolicPacket());

            return _packetsForReading.DequeueOrNull();
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return null;
        }

        public override List<MeterEvent> Value { get; protected set; }
    }
}