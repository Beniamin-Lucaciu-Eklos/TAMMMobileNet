using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.Firmware
{
    public class ImageTransferInitiateForUniTSMethod : DLMSMethod<DLMSImageTransferInitiateInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_UPDATE };

        public ImageTransferInitiateForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSImageTransferInitiateInfo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ImageTransferInitiateForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return Value.TypedValue; } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }
    }
}
