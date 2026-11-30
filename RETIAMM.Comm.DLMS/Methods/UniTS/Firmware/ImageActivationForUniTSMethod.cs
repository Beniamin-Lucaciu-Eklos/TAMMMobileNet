using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.Firmware
{
    public class ImageActivationForUniTSMethod : DLMSMethod<sbyte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_UPDATE };


        public ImageActivationForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ImageActivationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple((byte)0); } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }
    }
}
