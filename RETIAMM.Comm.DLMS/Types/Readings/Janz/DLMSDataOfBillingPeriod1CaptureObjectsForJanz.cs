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
    public class DLMSDataOfBillingPeriod1CaptureObjectsForJanz : EnergyLoadProfileCaptureObjects
    {
        private enum CaptureObjectConfiguration
        {
            Config1,
            Config2
        }

        private Func<object[], CaptureObjectConfiguration> GetCaptureObjectConfiguration = (objectArray) => objectArray.Length == 7 ? CaptureObjectConfiguration.Config1 : CaptureObjectConfiguration.Config2;


        public DLMSDataOfBillingPeriod1CaptureObjectsForJanz(object[] rawValues)
           : base(rawValues, DeviceReadingSamplingKind.Monthly, null)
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
            else if(configuration == CaptureObjectConfiguration.Config2)
            {
                ActiveEnergyImportT1 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[1], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T1 };
                ActiveEnergyImportT1.ApplyConversionIfNeeded();
                ActiveEnergyImportT2 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T2 };
                ActiveEnergyImportT2.ApplyConversionIfNeeded();
                ActiveEnergyImportT3 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T3 };
                ActiveEnergyImportT3.ApplyConversionIfNeeded();
                ActiveEnergyImportT4 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T4 };
                ActiveEnergyImportT4.ApplyConversionIfNeeded();

                ActiveEnergyExportT1 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyExport) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T1 };
                ActiveEnergyExportT1.ApplyConversionIfNeeded();
                ActiveEnergyExportT2 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyExport) { Value = (uint)RawValues[6], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T2 };
                ActiveEnergyExportT2.ApplyConversionIfNeeded();
                ActiveEnergyExportT3 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyExport) { Value = (uint)RawValues[7], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T3 };
                ActiveEnergyExportT3.ApplyConversionIfNeeded();
                ActiveEnergyExportT4 = new DeviceReadingSample(DeviceReadingKind.ActiveEnergyExport) { Value = (uint)RawValues[8], UnitMeasure = UnitMeasures.Wh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T4 };
                ActiveEnergyExportT4.ApplyConversionIfNeeded();

                ReactiveEnergyQIT1 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQI) { Value = (uint)RawValues[9], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T1 };
                ReactiveEnergyQIT1.ApplyConversionIfNeeded();
                ReactiveEnergyQIT2 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQI) { Value = (uint)RawValues[10], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T2 };
                ReactiveEnergyQIT2.ApplyConversionIfNeeded();
                ReactiveEnergyQIT3 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQI) { Value = (uint)RawValues[11], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T3 };
                ReactiveEnergyQIT3.ApplyConversionIfNeeded();
                ReactiveEnergyQIT4 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQI) { Value = (uint)RawValues[12], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T4 };
                ReactiveEnergyQIT4.ApplyConversionIfNeeded();

                ReactiveEnergyQIIT1 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQII) { Value = (uint)RawValues[13], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T1 };
                ReactiveEnergyQIIT1.ApplyConversionIfNeeded();
                ReactiveEnergyQIIT2 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQII) { Value = (uint)RawValues[14], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T2 };
                ReactiveEnergyQIIT2.ApplyConversionIfNeeded();
                ReactiveEnergyQIIT3 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQII) { Value = (uint)RawValues[15], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T3 };
                ReactiveEnergyQIIT3.ApplyConversionIfNeeded();
                ReactiveEnergyQIIT4 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQII) { Value = (uint)RawValues[16], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T4 };
                ReactiveEnergyQIIT4.ApplyConversionIfNeeded();

                ReactiveEnergyQIIIT1 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIII) { Value = (uint)RawValues[17], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T1 };
                ReactiveEnergyQIIIT1.ApplyConversionIfNeeded();
                ReactiveEnergyQIIIT2 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIII) { Value = (uint)RawValues[18], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T2 };
                ReactiveEnergyQIIIT2.ApplyConversionIfNeeded();
                ReactiveEnergyQIIIT3 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIII) { Value = (uint)RawValues[19], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T3 };
                ReactiveEnergyQIIIT3.ApplyConversionIfNeeded();
                ReactiveEnergyQIIIT4 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIII) { Value = (uint)RawValues[20], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T4 };
                ReactiveEnergyQIIIT4.ApplyConversionIfNeeded();

                ReactiveEnergyQIVT1 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIV) { Value = (uint)RawValues[21], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T1 };
                ReactiveEnergyQIVT1.ApplyConversionIfNeeded();
                ReactiveEnergyQIVT2 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIV) { Value = (uint)RawValues[22], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T2 };
                ReactiveEnergyQIVT2.ApplyConversionIfNeeded();
                ReactiveEnergyQIVT3 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIV) { Value = (uint)RawValues[23], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T3 };
                ReactiveEnergyQIVT3.ApplyConversionIfNeeded();
                ReactiveEnergyQIVT4 = new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIV) { Value = (uint)RawValues[24], UnitMeasure = UnitMeasures.Varh, Representation = DeviceReadingRepresentation.Index, Tariff = DeviceReadingTariff.T4 };
                ReactiveEnergyQIVT4.ApplyConversionIfNeeded();

                MaximumDemandPowerActiveImport = new DeviceReadingSample(DeviceReadingKind.ActivePowerImport) { Value = (uint)RawValues[25], UnitMeasure = UnitMeasures.W, Timestamp = DLMSHelper.ConvertRawClockDataToDateTime(RawValues[26]), Representation = DeviceReadingRepresentation.Max, Tariff = DeviceReadingTariff.All };
                MaximumDemandPowerActiveImport.ApplyConversionIfNeeded();

                MaximumDemandPowerActiveExport = new DeviceReadingSample(DeviceReadingKind.ActivePowerExport) { Value = (uint)RawValues[27], UnitMeasure = UnitMeasures.W, Timestamp = DLMSHelper.ConvertRawClockDataToDateTime(RawValues[28]), Representation = DeviceReadingRepresentation.Max, Tariff = DeviceReadingTariff.All };
                MaximumDemandPowerActiveExport.ApplyConversionIfNeeded();
            }
            

        }


    }
}
