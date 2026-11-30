using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSM;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.General
{
    public class ResetEventLogForUniTSMethod : DLMSMethod<sbyte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.EVENT_LOGBOOK_RESET };

        public ResetEventLogForUniTSMethod(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ResetEventLogForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }


        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple(Value); } }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(0);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.EventLogBookEntriesInUse.SetValue(0, ValueException);
        }
    }
}
