using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Enigma.Types;
using RETIAMM.Comm.Enigma.Extensions;
using TSM.Enigma.DataType;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class DataAndSmsPhoneNumbersAttribute : EnigmaFieldBase<DataAndSmsPhoneNumbersStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.ENIGMA_NEXT,
            ModelParam.ENIGMA_DRONE_KOMPACT,
        };

        public DataAndSmsPhoneNumbersAttribute()
            : this(null)
        {
        }

        public DataAndSmsPhoneNumbersAttribute(IDevice device)
            : base(0x76, DeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DataAndSmsPhoneNumbersStructure();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DataAndSmsPhoneNumbersAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            var enigmaValues = valuesForReading.Enigma;

            DoSafe(() => enigmaValues.PrimaryDataClientNumber.SetValue(Value.QPrimaryDataClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.PrimaryDataClientNumber.Invalidate(ex));

            DoSafe(() => enigmaValues.SMSMainClientNumber.SetValue(Value.QSMSMainClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.SMSMainClientNumber.Invalidate(ex));

            DoSafe(() => enigmaValues.SMSPostcardsClientNumber.SetValue(Value.QSMSPostcardsClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.SMSPostcardsClientNumber.Invalidate(ex));

            DoSafe(() => enigmaValues.SMSAlarmsClientNumber.SetValue(Value.QSMSAlarmsClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.SMSAlarmsClientNumber.Invalidate(ex));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            if (Value.QPrimaryDataClientNumber.IsValueTouched())
                enigmaForReading.PrimaryDataClientNumber.SetValue(enigmaForWriting.PrimaryDataClientNumber.Value, enigmaForWriting.PrimaryDataClientNumber.ValueException);

            if (Value.QSMSMainClientNumber.IsValueTouched())
                enigmaForReading.SMSMainClientNumber.SetValue(enigmaForWriting.SMSMainClientNumber.Value, enigmaForWriting.SMSMainClientNumber.ValueException);

            if (Value.QSMSPostcardsClientNumber.IsValueTouched())
                enigmaForReading.SMSPostcardsClientNumber.SetValue(enigmaForWriting.SMSPostcardsClientNumber.Value, enigmaForWriting.SMSPostcardsClientNumber.ValueException);

            if (Value.QSMSAlarmsClientNumber.IsValueTouched())
                enigmaForReading.SMSAlarmsClientNumber.SetValue(enigmaForWriting.SMSAlarmsClientNumber.Value, enigmaForWriting.SMSAlarmsClientNumber.ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            QSetClientNumber(Value.QPrimaryDataClientNumber,
                                    enigmaForReading.PrimaryDataClientNumber.Value,
                                    enigmaForWriting.PrimaryDataClientNumber.Value);

            QSetClientNumber(Value.QSMSMainClientNumber,
                                    enigmaForReading.SMSMainClientNumber.Value,
                                    enigmaForWriting.SMSMainClientNumber.Value);

            QSetClientNumber(Value.QSMSPostcardsClientNumber,
                                    enigmaForReading.SMSPostcardsClientNumber.Value,
                                    enigmaForWriting.SMSPostcardsClientNumber.Value);

            QSetClientNumber(Value.QSMSAlarmsClientNumber,
                                    enigmaForReading.SMSAlarmsClientNumber.Value,
                                    enigmaForWriting.SMSAlarmsClientNumber.Value);

            SetValue(Value);
        }

        private void QSetClientNumber(QualifiedByteArray destination, string valueForReading, string valueForWriting)
        {
            if (!valueForWriting.IsNullOrWhiteSpace() && !valueForWriting.StartsWith("+"))
                valueForWriting = "+" + valueForWriting;

            if (valueForWriting != valueForReading)
                destination.Value = valueForWriting.ToByteArrayWithZerosIfNull(destination.Size);
        }

        public override DataAndSmsPhoneNumbersStructure Value { get; protected set; }
    }
}