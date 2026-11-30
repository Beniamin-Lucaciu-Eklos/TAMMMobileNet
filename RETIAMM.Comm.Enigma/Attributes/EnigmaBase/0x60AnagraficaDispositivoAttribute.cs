using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Enigma.Types;
using TSM.Enigma.DataType;
using RETIAMM.Comm.Enigma.Helpers;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class AnagraficaDispositivoAttribute : EnigmaFieldBase<AnagraficaDispositivoStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.ENIGMA_NEXT,
            ModelParam.ENIGMA_DRONE_KOMPACT,
        };

        public AnagraficaDispositivoAttribute()
            : this(null)
        {
        }

        public AnagraficaDispositivoAttribute(IDevice device)
            : base(0x60, DeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new AnagraficaDispositivoStructure();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AnagraficaDispositivoAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            var enigmaForReading = valuesForReading.Enigma;

            DoSafe(() => enigmaForReading.RawReadAnagraficaDispositivo.SetValue(Value, ValueException),
                    ex => enigmaForReading.RawReadAnagraficaDispositivo.Invalidate(ex));

            DoSafe(() => valuesForReading.SerialNumber.SetValue(Value.QSerialNumber.Value, ValueException),
                    ex => valuesForReading.SerialNumber.Invalidate(ex));

            DoSafe(() => enigmaForReading.AuthorityCode.SetValue(Value.QAuthorityCode.Value, ValueException),
                    ex => enigmaForReading.AuthorityCode.Invalidate(ex));

            DoSafe(() => enigmaForReading.EndOfMetrologicalDay.SetValue(EnigmaHelper.ExtractEndOfMetrologicalDay(Value.QEndOfMetrologicDay.Value), ValueException),
                    ex => enigmaForReading.EndOfMetrologicalDay.Invalidate(ex));

            DoSafe(() => enigmaForReading.Disco.SetValue(EnigmaHelper.ExtractDisco(Value.QDisco.Value), ValueException),
                    ex => enigmaForReading.Disco.Invalidate(ex));

            DoSafe(() => enigmaForReading.GeoPosition.SetValue(new GeoPosition(Value.QGEOCoord.Value.Latitude, Value.QGEOCoord.Value.Longitude)),
                    ex => enigmaForReading.GeoPosition.Invalidate(ex));

            DoSafe(() => enigmaForReading.CustomerCode.SetValue(EnigmaHelper.ExtractCustomerCode(Value.QCustomerCode.Value), ValueException),
                    ex => enigmaForReading.CustomerCode.Invalidate(ex));

            DoSafe(() => valuesForReading.FirmwareVersion.SetValue(EnigmaHelper.ExtractFirmwareVersion(Value.QFirmwareVersion.Value), ValueException),
                    ex => valuesForReading.FirmwareVersion.Invalidate(ex));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            enigmaForReading.RawReadAnagraficaDispositivo.SetValue(Value, ValueException);

            enigmaForReading.AuthorityCode.SetValue(enigmaForWriting.AuthorityCode.Value,
                                                    enigmaForWriting.AuthorityCode.ValueException);

            enigmaForReading.Disco.SetValue(enigmaForWriting.Disco.Value, enigmaForWriting.Disco.ValueException);

            enigmaForReading.GeoPosition.SetValue(new GeoPosition(enigmaForWriting.GeoPosition.Value),
                                                        enigmaForWriting.GeoPosition.ValueException);

            enigmaForReading.CustomerCode.SetValue(enigmaForWriting.CustomerCode.Value,
                                                            enigmaForWriting.CustomerCode.ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            AnagraficaDispositivoStructure lastReadStructure = (AnagraficaDispositivoStructure)enigmaForReading.RawReadAnagraficaDispositivo.Value;

            if (enigmaForWriting.AuthorityCode.IsValid)
                lastReadStructure.QAuthorityCode.Value = enigmaForWriting.AuthorityCode.Value;

            if (enigmaForWriting.Disco.IsValid)
                lastReadStructure.QDisco.Value = EnigmaHelper.BuildDisco(enigmaForWriting.Disco.Value);

            if (enigmaForWriting.GeoPosition.IsValid)
                lastReadStructure.QGEOCoord.Value = new GEOCoord(enigmaForWriting.GeoPosition.Value.Latitude.DecimalValue,
                                                                    enigmaForWriting.GeoPosition.Value.Longitude.DecimalValue);

            if (enigmaForWriting.CustomerCode.IsValid)
                lastReadStructure.QCustomerCode.Value = EnigmaHelper.BuildCustomerCode(enigmaForWriting.CustomerCode.Value);

            SetValue(lastReadStructure);
        }

        public override AnagraficaDispositivoStructure Value { get; protected set; }
    }
}