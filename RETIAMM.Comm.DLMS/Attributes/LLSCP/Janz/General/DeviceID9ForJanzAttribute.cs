using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class DeviceID9ForJanzAttribute : DeviceIDBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.SRN;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.DEVICE_ID };

        public DeviceID9ForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 1, 8, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceID9ForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);

            Value = Value.Substring(0, 18);
        }
    }
}
