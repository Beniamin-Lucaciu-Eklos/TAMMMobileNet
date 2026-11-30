using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class PM1LogBookEntriesInUseForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_LOGBOOK_ENTRIES_COUNT;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_LOGBOOK_ENTRIES_COUNT };

        public PM1LogBookEntriesInUseForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 6, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1LogBookEntriesInUseForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
