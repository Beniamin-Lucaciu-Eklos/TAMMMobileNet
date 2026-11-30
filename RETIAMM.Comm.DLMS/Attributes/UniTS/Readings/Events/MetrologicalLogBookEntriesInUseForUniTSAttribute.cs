using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class MetrologicalLogBookEntriesInUseForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE };

        public MetrologicalLogBookEntriesInUseForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 1, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogBookEntriesInUseForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogBookEntriesInUse.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogBookEntriesInUse.Invalidate(exInvalidate);
        }
    }
}