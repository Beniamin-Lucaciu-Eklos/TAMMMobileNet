using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Globalization;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class FirmwareUpdateMethod : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_UPDATE };

        public FirmwareUpdateMethod(IDevice device)
            : base(CTRObj.Pdr, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareUpdateMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string vf = valuesForWriting.FirmwareVersion.Value;

            DateTime activationDate = valuesForReading.LocalTime.Value != null ? valuesForReading.LocalTime.Value.AddDays(-1) : new DateTime(2015, 1, 1, 1, 1, 1);
            SetValue(string.Format("{0};00000;{1};{2}", valuesForWriting.FirmwareImagePathFileName.Value, vf, activationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.FirmwareVersion.SetValue(valuesForWriting.FirmwareVersion.Value, valuesForWriting.FirmwareVersion.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return null;
        }

        public override CTRPacket FetchNextPacketForReading()
        {
            if (!_packetsForReading.WasFilled)
            {
                byte[] puk = CtrHelper.GeneratePuk();
                _packetsForReading.Enqueue(PacketBuilder.BuildIdentificationPacket(Device.Model, puk));
            }

            return _packetsForReading.DequeueOrNull();
        }

        public override string Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.UpdateFirmware;
            }
        }
    }
}