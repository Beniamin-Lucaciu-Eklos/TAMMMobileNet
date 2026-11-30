using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.Batteries
{
    public class BatteryChangeResetAuthorizationForUniTSMethod : DLMSMethod<sbyte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE_RESET };

        private const sbyte ScriptID = 0;

        public BatteryChangeResetAuthorizationForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 14, 255 }, 3, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeResetAuthorizationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override DLMS.TypedValue TypedValue { get { return DLMS.TypedValue.CreateSimple(Value); } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ScriptID);
        }
    }
}