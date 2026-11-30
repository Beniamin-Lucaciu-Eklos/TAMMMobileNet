using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventLogBookProfileEntriesForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.EVENT_LOGBOOK_PROFILE_ENTRIES;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.EVENT_LOGBOOK_PROFILE_ENTRIES };

        public EventLogBookProfileEntriesForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public EventLogBookProfileEntriesForUniTSAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventLogBookProfileEntriesForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.EventLogBookEntriesCount.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.EventLogBookEntriesCount.Invalidate(exInvalidate);
        }
    }
}
