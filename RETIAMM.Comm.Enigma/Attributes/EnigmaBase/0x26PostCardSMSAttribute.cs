using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Enigma.Types;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class PostCardSMSMethod : EnigmaFieldBase<PostCardSMSStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.ENIGMA_NEXT,
            ModelParam.ENIGMA_DRONE_KOMPACT
        };

        public PostCardSMSMethod()
            : this(null)
        {
        }

        public PostCardSMSMethod(IDevice device)
            : base(0x26, DeviceFieldWriteMode.Exec, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new PostCardSMSStructure();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PostCardSMSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            enigmaForReading.PostCardReasonValue.SetValue(enigmaForWriting.PostCardReasonValue.Value,
                                                            enigmaForWriting.PostCardReasonValue.ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            if (enigmaForWriting.PostCardReasonValue.IsValid)
                Value.PostCardReason = BuildPostCardReasonValueBytes(enigmaForWriting.PostCardReasonValue.Value);
            
            SetValue(Value);
        }

        private byte BuildPostCardReasonValueBytes(EnigmaPostCardReasonValues value)
        {
            switch (value)
            {
                case EnigmaPostCardReasonValues.PrimoAvvio:
                    return 11;
                case EnigmaPostCardReasonValues.RiavvioDopoInterruzione:
                    return 12;
                case EnigmaPostCardReasonValues.ChiusuraTemporanea:
                    return 98;
                case EnigmaPostCardReasonValues.ChiusuraDefinitiva:
                    return 99;
                case EnigmaPostCardReasonValues.MRIReset:
                    return 1;
                case EnigmaPostCardReasonValues.MRISostituzione:
                    return 2;
                case EnigmaPostCardReasonValues.Altro:
                    return 255;
                case EnigmaPostCardReasonValues.None:
                    return 0;
                default:
                    throw new ArgumentException("Unknown Post Card Reason: " + value.ToString());
            }
        }

        public override PostCardSMSStructure Value { get; protected set; }
    }
}