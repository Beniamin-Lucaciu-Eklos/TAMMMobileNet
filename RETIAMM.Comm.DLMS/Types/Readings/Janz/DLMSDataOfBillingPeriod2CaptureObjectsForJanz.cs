using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Billing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSDataOfBillingPeriod2CaptureObjectsForJanz : EnergyLoadProfileCaptureObjects
    {
        private enum CaptureObjectConfiguration
        {
            Config1,
            Config2
        }

        private Func<object[], CaptureObjectConfiguration> GetCaptureObjectConfiguration = (objectArray) => objectArray.Length == 7 ? CaptureObjectConfiguration.Config1 : CaptureObjectConfiguration.Config2;

        public DLMSDataOfBillingPeriod2CaptureObjectsForJanz(object[] rawValues)
           : base(rawValues, DeviceReadingSamplingKind.Daily, null)
        {
        }

        protected override void OnAcquireRawValues()
        {
            CaptureObjectConfiguration configuration = GetCaptureObjectConfiguration(RawValues);

            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            if (configuration == CaptureObjectConfiguration.Config1)
            {
                ActiveEnergyImport = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[1], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.All };
                ActiveEnergyImport.ApplyConversionIfNeeded();
                ActiveEnergyImportT1 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T1 };
                ActiveEnergyImportT1.ApplyConversionIfNeeded();
                ActiveEnergyImportT2 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T2 };
                ActiveEnergyImportT2.ApplyConversionIfNeeded();
                ActiveEnergyImportT3 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T3 };
                ActiveEnergyImportT3.ApplyConversionIfNeeded();
                MaximumDemandPowerActiveImport = new DeviceReadingSample(DeviceReadingKind.ActivePowerImport) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasures.W, Timestamp = DLMSHelper.ConvertRawClockDataToDateTime(RawValues[6]), Representation = DeviceReadingRepresentation.Max, Tariff = DeviceReadingTariff.All };
                MaximumDemandPowerActiveImport.ApplyConversionIfNeeded();
            }
            else if (configuration == CaptureObjectConfiguration.Config2)
            {
                ActiveEnergyImport = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[1], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.All };
                ActiveEnergyImport.ApplyConversionIfNeeded();

                ActiveEnergyExport = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyExport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.All };
                ActiveEnergyExport.ApplyConversionIfNeeded();

                ReactiveEnergyQI = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQI) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQI.ApplyConversionIfNeeded();

                ReactiveEnergyQII = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQII) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQII.ApplyConversionIfNeeded();

                ReactiveEnergyQIII = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIII) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQIII.ApplyConversionIfNeeded();

                ReactiveEnergyQIV = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIV) { Value = (uint)RawValues[6], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.All };
                ReactiveEnergyQIV.ApplyConversionIfNeeded();
            }


        }
    }
}
