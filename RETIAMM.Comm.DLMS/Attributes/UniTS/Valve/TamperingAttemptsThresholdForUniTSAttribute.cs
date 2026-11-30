using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Valve
{
    public class TamperingAttemptsThresholdForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD };

        public TamperingAttemptsThresholdForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 25, 255 }, 21, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TamperingAttemptsThresholdForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateArray(TSM.DLMS.TypedValue.CreateSimple(this.Value)); } }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(((object[])value)[0]);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue(Value != 0 ? Value : (uint?)null, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.Invalidate(exInvalidate);
        }
    }
}