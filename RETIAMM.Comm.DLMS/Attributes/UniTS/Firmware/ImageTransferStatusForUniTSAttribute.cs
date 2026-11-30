using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class ImageTransferStatusForUniTSAttribute : DLMSAttribute<FirmwareTransferStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_UPDATE };

        public ImageTransferStatusForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ImageTransferStatusForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            int byValue = (byte)value;

            switch (byValue)
            {
                case 0:
                    this.Value = FirmwareTransferStatus.TransferStatusTransferNotInitiated;
                    break;
                case 1:
                    this.Value = FirmwareTransferStatus.TransferStatusTransferInitiatedAndAllBlockSent;
                    break;
                case 2:
                    this.Value = FirmwareTransferStatus.TransferStatusVerificationStarted;
                    break;
                case 3:
                    this.Value = FirmwareTransferStatus.TransferStatusVerificationSuccessful;
                    break;
                case 4:
                    this.Value = FirmwareTransferStatus.TransferStatusVerificationFailed;
                    break;
                case 5:
                    this.Value = FirmwareTransferStatus.TransferStatusActivationStarted;
                    break;
                case 6:
                    this.Value = FirmwareTransferStatus.TransferStatusActivationSuccessful;
                    break;
                case 7:
                    this.Value = FirmwareTransferStatus.TransferStatusActivationFailed;
                    break;
                default:
                    this.Value = FirmwareTransferStatus.Unknown;
                    break;
            }
        }

        public override FirmwareTransferStatus Value { get; protected set; }
    }
}
