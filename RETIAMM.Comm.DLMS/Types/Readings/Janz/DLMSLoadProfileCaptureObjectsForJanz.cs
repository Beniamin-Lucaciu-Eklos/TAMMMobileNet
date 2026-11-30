using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Billing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSLoadProfileCaptureObjectsForJanz : EnergyLoadProfileCaptureObjects
    {
        private enum CaptureObjectConfiguration
        {
            Config1,
            Config2
        }

        private Func<object[], CaptureObjectConfiguration> GetCaptureObjectConfiguration = (objectArray) => objectArray.Length == 3 ? CaptureObjectConfiguration.Config1 : CaptureObjectConfiguration.Config2;

        public DLMSLoadProfileCaptureObjectsForJanz(object[] rawValues)
           : this(rawValues, DeviceReadingSamplingKind.QHourly, null)
        {
        }

        public DLMSLoadProfileCaptureObjectsForJanz(object[] rawValues, DeviceReadingSamplingKind samplingKind, uint? samplingPeriod)
          : base(rawValues, samplingKind, samplingPeriod)
        {
        }

        protected override void OnAcquireRawValues()
        {
            CaptureObjectConfiguration configuration = GetCaptureObjectConfiguration(RawValues);

            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            LoadProfileStatusFlags = JanzHelper.ParseAMRProfileStatus((byte)RawValues[1]);

            if (configuration == CaptureObjectConfiguration.Config1)
            {
                ActiveEnergyImport = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Delta, Tariff = DeviceReadingTariff.All };
                ActiveEnergyImport.ApplyConversionIfNeeded();
            }
            else if (configuration == CaptureObjectConfiguration.Config2)
            {
                ActiveEnergyImport = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Delta, Tariff = DeviceReadingTariff.All };
                ActiveEnergyImport.ApplyConversionIfNeeded();

                ActiveEnergyExport = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyExport) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Delta, Tariff = DeviceReadingTariff.All };
                ActiveEnergyExport.ApplyConversionIfNeeded();

                ReactiveEnergyQI = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQI) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Delta, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQI.ApplyConversionIfNeeded();

                ReactiveEnergyQII = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQII) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Delta, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQII.ApplyConversionIfNeeded();

                ReactiveEnergyQIII = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIII) { Value = (uint)RawValues[6], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Delta, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQIII.ApplyConversionIfNeeded();

                ReactiveEnergyQIV = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIV) { Value = (uint)RawValues[7], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Delta, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQIV.ApplyConversionIfNeeded();
            }
        }

        public override DeviceReading ToDeviceReading()
        {
            DeviceReading reading = base.ToDeviceReading();

            DeviceReadingValidity validity = LoadProfileStatusFlags.GetFlag(LoadProfileStatusValues.Invalid)
                ? DeviceReadingValidity.Invalido
                : DeviceReadingValidity.Ok;

            reading.Validity = validity;

            return reading;
        }

    }
}
