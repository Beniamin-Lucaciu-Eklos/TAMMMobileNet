using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Devices.Readings.Trace;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class TraceHourTempAttribute : CtrFieldBase<List<MeterTrace>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.TRACE_T_H };

        public TraceHourTempAttribute(IDevice device)
            : base(CTRObj.T_h, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TraceHourTempAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireTraceCValue(value as List<CTRPacket>);
            if (sr.Trace != null)
            {
                this.Value = sr.Trace;
            }
            else
                this.Value = null;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            DownloadedMeterTrace trace = new DownloadedMeterTrace(DateTime.Now, Value);
            valuesForReading.TraceTH.SetValue(trace, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TraceTH.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return null;
        }

        public override CTRPacket FetchNextPacketForReading()
        {
            if (!_packetsForReading.WasFilled)
                _packetsForReading.EnqueueRange(PacketBuilder.BuildTracePackets(Device.Model, ObjID));

            return _packetsForReading.DequeueOrNull();
        }

        public override List<MeterTrace> Value { get; protected set; }
    }
}
