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
    public class TraceHourConvertedFlowAttribute : CtrFieldBase<List<MeterTrace>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.TRACE_QB_H };

        public TraceHourConvertedFlowAttribute(IDevice device)
            : base(CTRObj.Qb_h, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TraceHourConvertedFlowAttribute), SupportedMicroOpeParam, SupportedModelParams);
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
            valuesForReading.TraceQbH.SetValue(trace, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TraceQbH.Invalidate(exInvalidate);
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
