using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class MetrologicalEventCounterForUniTSAttribute : DLMSNumericAttribute<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.METROLOGICAL_LOGBOOK;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.METROLOGICAL_LOGBOOK };

        public MetrologicalEventCounterForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 15, 1, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalEventCounterForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}