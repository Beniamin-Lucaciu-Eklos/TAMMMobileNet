using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventLogBookEntriesInUseForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.EVENT_LOGBOOK_ENTRIES;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.EVENT_LOGBOOK_ENTRIES };

        public EventLogBookEntriesInUseForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public EventLogBookEntriesInUseForUniTSAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventLogBookEntriesInUseForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.EventLogBookEntriesInUse.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.EventLogBookEntriesInUse.Invalidate(exInvalidate);
        }
    }
}
