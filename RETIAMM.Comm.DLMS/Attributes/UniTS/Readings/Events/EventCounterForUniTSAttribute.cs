using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventCounterForUniTSAttribute : DLMSNumericAttribute<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.EVENT_LOGBOOK };

        public EventCounterForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 15, 2, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public EventCounterForUniTSAttribute(byte[] obis, int classID, int id,  IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventCounterForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}