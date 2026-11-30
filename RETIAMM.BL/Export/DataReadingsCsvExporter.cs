using RETIAMM.BL.Devices.Readings;
using RETIAMM.BL.Settings;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Export
{
    public class DataReadingsCsvExporter
    {
        private readonly CultureInfo _cultureInfo;

        private const string MonthlyDataFilePrefix = "BILLINGDATA_MONTHLY";
        private const string DailyDataFilePrefix = "BILLINGDATA_DAILY";
        private const string TraceDataFilePrefix = "LOADDATA";
        private const string EventsDataFilePrefix = "EVENTS";

        public DataReadingsCsvExporter(CultureInfo cultureInfo)
        {
            _cultureInfo = cultureInfo;
        }
        

        public void ExportMetrologicalLogBooks(IDeviceIdentity identity, CtrDownloadedMeterEvents metrologicalEventLogs, DeviceModelNames modelName)
        {
            try
            {
                string fileTitle = string.Concat(EventsDataFilePrefix, "_", DeviceEventKind.Metrologic);
                string pathFileName = BuildPathFileNameWithTitle(identity, fileTitle, DateTime.MinValue, DateTime.MinValue);

                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}");

                string header = string.Format(format, "Date", "ID", "Code", "Description");
                sb.AppendLine(header);

                if (!metrologicalEventLogs.Records.IsNullOrWhiteSpace())
                {
                    List<ReadingCtrMetrologicalEvent> eventlogs = metrologicalEventLogs.Records.Select(x => new ReadingCtrMetrologicalEvent(x, modelName)).ToList();

                    foreach (var item in eventlogs.OrderByDescending(x => x.MeterEvent.ProgressivoEvento))
                    {
                        sb.AppendLine(string.Format(_cultureInfo, format,
                                                    item.MeterEvent.DataEvento.ToString(DateTimeExtensions.FullDateTimeFormatString, _cultureInfo),
                                                    item.MeterEvent.ProgressivoEvento,
                                                    item.MeterEvent.HexEvento,
                                                    item.EventDescription));
                    }
                }

                File.WriteAllText(pathFileName, sb.ToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }


        public void ExportMetrologicalLogBooks(IDeviceIdentity identity, List<MetrologicalEventLogBookCaptureObjects> metrologicalEventLogs)
        {
            try
            {
                string fileTitle = string.Concat(EventsDataFilePrefix, "_", DeviceEventKind.Metrologic);
                string pathFileName = BuildPathFileNameWithTitle(identity, fileTitle, DateTime.MinValue, DateTime.MinValue);

                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}");

                string header = string.Format(format, "Date", "ID", "Code", "Description");
                sb.AppendLine(header);

                foreach (var item in metrologicalEventLogs.OrderByDescending(x => x.EventCounter))
                {
                    var deviceEventsInfo = DLMSDeviceEventsInfo.GetDeviceEventsInfo(item.EventCode);
                    string dlmsUnitsEventCodeLocalized = ReadingEventLog.GetDlmsUnitsEventCodeLocalized(deviceEventsInfo, item.EventCode);

                    sb.AppendLine(string.Format(_cultureInfo, format,
                                                item.UnixTime.ToString(DateTimeExtensions.FullDateTimeFormatString, _cultureInfo),
                                                item.EventCounter,
                                                item.EventCode,
                                                dlmsUnitsEventCodeLocalized));
                }

                File.WriteAllText(pathFileName, sb.ToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void ExportEventLogBooks(IDeviceIdentity identity, List<EventLogBookCaptureObjects> eventLogBooks)
        {
            try
            {
                string fileTitle = string.Concat(EventsDataFilePrefix, "_", DeviceEventKind.Standard);
                string pathFileName = BuildPathFileNameWithTitle(identity, fileTitle, DateTime.MinValue, DateTime.MinValue);

                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}");

                string header = string.Format(format, "Date", "ID", "Code", "Description");
                sb.AppendLine(header);

                foreach (var item in eventLogBooks.OrderByDescending(x => x.EventCounter))
                {
                    var deviceEventsInfo = DLMSDeviceEventsInfo.GetDeviceEventsInfo(item.EventCode);
                    string dlmsUnitsEventCodeLocalized = ReadingEventLog.GetDlmsUnitsEventCodeLocalized(deviceEventsInfo, item.EventCode);

                    sb.AppendLine(string.Format(_cultureInfo, format,
                                                item.UnixTime.ToString(DateTimeExtensions.FullDateTimeFormatString, _cultureInfo),
                                                item.EventCounter,
                                                item.EventCode,
                                                dlmsUnitsEventCodeLocalized));
                }

                File.WriteAllText(pathFileName, sb.ToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void ExportDeviceEvents(IDeviceIdentity identity, DeviceEventKind eventKind, DeviceEventsSearchResult eventsSearchResult)
        {
            try
            {
                string fileTitle = string.Concat(EventsDataFilePrefix, "_", eventKind);
                string pathFileName = BuildPathFileNameWithTitle(identity, fileTitle,
                                                                    eventsSearchResult.SearchCriteria.From ?? DateTime.MinValue,
                                                                    eventsSearchResult.SearchCriteria.To ?? DateTime.MinValue);

                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}");

                string header = string.Format(format, "Date", "ID", "Code", "Description");

                sb.AppendLine(header);

                foreach (var item in eventsSearchResult.Events.OrderBy(x => x.Timestamp))
                {
                    byte eventCode;
                    byte.TryParse(item.Code, out eventCode);
                    ReadingDeviceEvent eventHelper = new ReadingDeviceEvent(identity.Model, item);
                    sb.AppendLine(string.Format(_cultureInfo, format,
                                                item.Timestamp.ToString(DateTimeExtensions.FullDateTimeFormatString, _cultureInfo),
                                                item.ID,
                                                item.Code,
                                                eventHelper.LocalizedDescription));
                }

                File.WriteAllText(pathFileName, sb.ToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void ExportDailyLoadProfiles(IDeviceIdentity identity, List<DailyLoadProfileCaptureObjects> dailyLoadProfiles)
        {
            try
            {
                string pathFileName = BuildPathFileNameWithTitle(identity, DailyDataFilePrefix,
                                                        DateTime.MinValue,
                                                        DateTime.MaxValue);

                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}", separator, "{4}");

                string header = string.Format(format, "UnixSeconds", "UnixTime", "DailyDiagnostics", "Vb", "Ve");
                sb.AppendLine(header);

                foreach (var item in dailyLoadProfiles.OrderByDescending(x => x.UnixSeconds))
                {
                    sb.AppendLine(string.Format(_cultureInfo, format,
                                                item.UnixSeconds,
                                                item.UnixTime.ToString(DateTimeExtensions.FullDateTimeFormatString, _cultureInfo),
                                                item.Diagnostics,
                                                item.RawVB,
                                                item.RawVE));
                }

                File.WriteAllText(pathFileName, sb.ToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void ExportDailyEnergySamples(IDeviceIdentity identity, DeviceReadingsSearchResult dailyEnergySearchResult)
        {
            try
            {
                string pathFileName = BuildPathFileNameWithTitle(identity, DailyDataFilePrefix,
                                                        dailyEnergySearchResult.SearchCriteria.From ?? DateTime.MinValue,
                                                        dailyEnergySearchResult.SearchCriteria.To ?? DateTime.MinValue);

                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}", separator, "{4}",
                                                separator, "{5}", separator, "{6}", separator, "{7}", separator, "{8}",
                                                separator, "{9}", separator, "{10}", separator, "{11}", separator, "{12}",
                                                separator, "{13}", separator, "{14}", separator);

                string header = string.Format(format, "Date",
                                                        "Status",
                                                        "Period",
                                                        "Active Energy Import",
                                                        "UM",
                                                        "Active Energy Export",
                                                        "UM",
                                                        "Reactive Energy QI",
                                                        "UM",
                                                        "Reactive Energy QII",
                                                        "UM",
                                                        "Reactive Energy QIII",
                                                        "UM",
                                                        "Reactive Energy QIV",
                                                        "UM");

                sb.AppendLine(header);

                string fixedStatus = DeviceReadingValidity.Ok.ToString();
                const string fixedPeriod = "Daily";

                Func<List<DeviceReadingSample>, DeviceReadingKind, DeviceReadingSample> GetDailySample = (samples, kind) => samples.Where(x => x.Kind == kind && x.Representation == DeviceReadingRepresentation.Index && x.Tariff == DeviceReadingTariff.All).FirstOrDefault();

                foreach (var reading in dailyEnergySearchResult.Readings.OrderBy(x => x.Timestamp))
                {
                    var activeEnergyImport = GetDailySample(reading.Data, DeviceReadingKind.ActiveEnergyImport);
                    var activeEnergyExport = GetDailySample(reading.Data, DeviceReadingKind.ActiveEnergyExport);
                    var reactiveEnergyQI = GetDailySample(reading.Data, DeviceReadingKind.ReactiveEnergyQI);
                    var reactiveEnergyQII = GetDailySample(reading.Data, DeviceReadingKind.ReactiveEnergyQII);
                    var reactiveEnergyQIII = GetDailySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIII);
                    var reactiveEnergyQIV = GetDailySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIV);

                    sb.AppendLine(string.Format(_cultureInfo, format,
                                                FormatSampleDateTime(reading.Timestamp),
                                                fixedStatus,
                                                fixedPeriod,
                                                FormatReadingSampleValue(activeEnergyImport),
                                                FormatReadingSampleUnitMeasure(activeEnergyImport),
                                                FormatReadingSampleValue(activeEnergyExport),
                                                FormatReadingSampleUnitMeasure(activeEnergyExport),
                                                FormatReadingSampleValue(reactiveEnergyQI),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQI),
                                                FormatReadingSampleValue(reactiveEnergyQII),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQII),
                                                FormatReadingSampleValue(reactiveEnergyQIII),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIII),
                                                FormatReadingSampleValue(reactiveEnergyQIV),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIV)
                                   ));
                }

                File.WriteAllText(pathFileName, sb.ToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void ExportMonthlyEnergySamples(IDeviceIdentity identity, DeviceReadingsSearchResult monthlyEnergySearchResult)
        {
            try
            {
                string pathFileName = BuildPathFileNameWithTitle(identity, MonthlyDataFilePrefix,
                                                        monthlyEnergySearchResult.SearchCriteria.From ?? DateTime.MinValue,
                                                        monthlyEnergySearchResult.SearchCriteria.To ?? DateTime.MinValue);

                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}", separator, "{4}",
                                                separator, "{5}", separator, "{6}", separator, "{7}", separator, "{8}",
                                                separator, "{9}", separator, "{10}", separator, "{11}", separator, "{12}",
                                                separator, "{13}", separator, "{14}", separator, "{15}", separator,
                                                "{16}", separator, "{17}", separator, "{18}", separator, "{19}", separator,
                                                "{20}", separator, "{21}", separator, "{22}", separator, "{23}", separator,
                                                "{24}", separator, "{25}", separator, "{26}", separator, "{27}", separator,
                                                "{28}", separator, "{29}", separator, "{30}", separator, "{31}", separator,
                                                "{32}", separator, "{33}", separator, "{34}", separator, "{35}", separator,
                                                "{36}", separator, "{37}", separator, "{38}", separator, "{39}", separator,
                                                "{40}", separator, "{41}", separator, "{42}", separator, "{43}", separator,
                                                "{44}", separator, "{45}", separator, "{46}", separator, "{47}", separator,
                                                "{48}", separator, "{49}", separator, "{50}", separator, "{51}", separator,
                                                "{52}", separator, "{53}", separator, "{54}", separator, "{55}", separator,
                                                "{56}", separator);

                string header = string.Format(format, "Date",
                                                       "Status",
                                                       "Period",
                                                       "Active Energy Import T1",
                                                       "UM",
                                                       "Active Energy Import T2",
                                                       "UM",
                                                       "Active Energy Import T3",
                                                       "UM",
                                                       "Active Energy Import T4",
                                                       "UM",
                                                       "Active Energy Export T1",
                                                       "UM",
                                                       "Active Energy Export T2",
                                                       "UM",
                                                       "Active Energy Export T3",
                                                       "UM",
                                                       "Active Energy Export T4",
                                                       "UM",
                                                       "Reactive Energy QI T1",
                                                       "UM",
                                                       "Reactive Energy QI T2",
                                                       "UM",
                                                       "Reactive Energy QI T3",
                                                       "UM",
                                                       "Reactive Energy QI T4",
                                                       "UM",
                                                       "Reactive Energy QII T1",
                                                       "UM",
                                                       "Reactive Energy QII T2",
                                                       "UM",
                                                       "Reactive Energy QII T3",
                                                       "UM",
                                                       "Reactive Energy QII T4",
                                                       "UM",
                                                       "Reactive Energy QIII T1",
                                                       "UM",
                                                       "Reactive Energy QIII T2",
                                                       "UM",
                                                       "Reactive Energy QIII T3",
                                                       "UM",
                                                       "Reactive Energy QIII T4",
                                                       "UM",
                                                       "Reactive Energy QIV T1",
                                                       "UM",
                                                       "Reactive Energy QIV T2",
                                                       "UM",
                                                       "Reactive Energy QIV T3",
                                                       "UM",
                                                       "Reactive Energy QIV T4",
                                                       "UM",
                                                       "Capture Time Max Demand Active Power Import",
                                                       "Max Demand Active Power Import",
                                                       "UM",
                                                       "Capture Time Max Demand Active Power Export",
                                                       "Max Demand Active Power Export",
                                                       "UM");

                sb.AppendLine(header);

                string fixedStatus = DeviceReadingValidity.Ok.ToString();
                const string fixedPeriod = "Monthly";

                Func<List<DeviceReadingSample>, DeviceReadingKind, DeviceReadingTariff, DeviceReadingSample> GetMonthlySample = (samples, kind, tariff) => samples.Where(x => x.Kind == kind && x.Representation == DeviceReadingRepresentation.Index && x.Tariff == tariff).FirstOrDefault();
                Func<List<DeviceReadingSample>, DeviceReadingKind, DeviceReadingSample> GetMaxDemandSample = (samples, kind) => samples.Where(x => x.Kind == kind && x.Representation == DeviceReadingRepresentation.Max && x.Tariff == DeviceReadingTariff.All).FirstOrDefault();

                foreach (var reading in monthlyEnergySearchResult.Readings.OrderBy(x => x.Timestamp))
                {
                    var activeEnergyImportT1 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyImport, DeviceReadingTariff.T1);
                    var activeEnergyImportT2 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyImport, DeviceReadingTariff.T2);
                    var activeEnergyImportT3 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyImport, DeviceReadingTariff.T3);
                    var activeEnergyImportT4 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyImport, DeviceReadingTariff.T4);
                    var activeEnergyExportT1 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyExport, DeviceReadingTariff.T1);
                    var activeEnergyExportT2 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyExport, DeviceReadingTariff.T2);
                    var activeEnergyExportT3 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyExport, DeviceReadingTariff.T3);
                    var activeEnergyExportT4 = GetMonthlySample(reading.Data, DeviceReadingKind.ActiveEnergyExport, DeviceReadingTariff.T4);
                    var reactiveEnergyQIT1 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQI, DeviceReadingTariff.T1);
                    var reactiveEnergyQIT2 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQI, DeviceReadingTariff.T2);
                    var reactiveEnergyQIT3 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQI, DeviceReadingTariff.T3);
                    var reactiveEnergyQIT4 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQI, DeviceReadingTariff.T4);
                    var reactiveEnergyQIIT1 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQII, DeviceReadingTariff.T1);
                    var reactiveEnergyQIIT2 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQII, DeviceReadingTariff.T2);
                    var reactiveEnergyQIIT3 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQII, DeviceReadingTariff.T3);
                    var reactiveEnergyQIIT4 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQII, DeviceReadingTariff.T4);
                    var reactiveEnergyQIIIT1 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIII, DeviceReadingTariff.T1);
                    var reactiveEnergyQIIIT2 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIII, DeviceReadingTariff.T2);
                    var reactiveEnergyQIIIT3 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIII, DeviceReadingTariff.T3);
                    var reactiveEnergyQIIIT4 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIII, DeviceReadingTariff.T4);
                    var reactiveEnergyQIVT1 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIV, DeviceReadingTariff.T1);
                    var reactiveEnergyQIVT2 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIV, DeviceReadingTariff.T2);
                    var reactiveEnergyQIVT3 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIV, DeviceReadingTariff.T3);
                    var reactiveEnergyQIVT4 = GetMonthlySample(reading.Data, DeviceReadingKind.ReactiveEnergyQIV, DeviceReadingTariff.T4);
                    var maxDemandActivePowerImport = GetMaxDemandSample(reading.Data, DeviceReadingKind.ActivePowerImport);
                    var maxDemandActivePowerExport = GetMaxDemandSample(reading.Data, DeviceReadingKind.ActivePowerExport);

                    sb.AppendLine(string.Format(_cultureInfo, format,
                                                FormatSampleDateTime(reading.Timestamp),
                                                fixedStatus,
                                                fixedPeriod,
                                                FormatReadingSampleValue(activeEnergyImportT1),
                                                FormatReadingSampleUnitMeasure(activeEnergyImportT1),
                                                FormatReadingSampleValue(activeEnergyImportT2),
                                                FormatReadingSampleUnitMeasure(activeEnergyImportT2),
                                                FormatReadingSampleValue(activeEnergyImportT3),
                                                FormatReadingSampleUnitMeasure(activeEnergyImportT3),
                                                FormatReadingSampleValue(activeEnergyImportT4),
                                                FormatReadingSampleUnitMeasure(activeEnergyImportT4),
                                                FormatReadingSampleValue(activeEnergyExportT1),
                                                FormatReadingSampleUnitMeasure(activeEnergyExportT1),
                                                FormatReadingSampleValue(activeEnergyExportT2),
                                                FormatReadingSampleUnitMeasure(activeEnergyExportT2),
                                                FormatReadingSampleValue(activeEnergyExportT3),
                                                FormatReadingSampleUnitMeasure(activeEnergyExportT3),
                                                FormatReadingSampleValue(activeEnergyExportT4),
                                                FormatReadingSampleUnitMeasure(activeEnergyExportT4),
                                                FormatReadingSampleValue(reactiveEnergyQIT1),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIT1),
                                                FormatReadingSampleValue(reactiveEnergyQIT2),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIT2),
                                                FormatReadingSampleValue(reactiveEnergyQIT3),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIT3),
                                                FormatReadingSampleValue(reactiveEnergyQIT4),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIT4),
                                                FormatReadingSampleValue(reactiveEnergyQIIT1),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIT1),
                                                FormatReadingSampleValue(reactiveEnergyQIIT2),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIT2),
                                                FormatReadingSampleValue(reactiveEnergyQIIT3),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIT3),
                                                FormatReadingSampleValue(reactiveEnergyQIIT4),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIT4),
                                                FormatReadingSampleValue(reactiveEnergyQIIIT1),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIIT1),
                                                FormatReadingSampleValue(reactiveEnergyQIIIT2),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIIT2),
                                                FormatReadingSampleValue(reactiveEnergyQIIIT3),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIIT3),
                                                FormatReadingSampleValue(reactiveEnergyQIIIT4),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIIIT4),
                                                FormatReadingSampleValue(reactiveEnergyQIVT1),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIVT1),
                                                FormatReadingSampleValue(reactiveEnergyQIVT2),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIVT2),
                                                FormatReadingSampleValue(reactiveEnergyQIVT3),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIVT3),
                                                FormatReadingSampleValue(reactiveEnergyQIVT4),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIVT4),
                                                FormatSampleDateTime(maxDemandActivePowerImport.Timestamp != null ? maxDemandActivePowerImport.Timestamp : null),
                                                FormatReadingSampleValue(maxDemandActivePowerImport),
                                                FormatReadingSampleUnitMeasure(maxDemandActivePowerImport),
                                                FormatSampleDateTime(maxDemandActivePowerExport != null ? maxDemandActivePowerExport.Timestamp: null),
                                                FormatReadingSampleValue(maxDemandActivePowerExport),
                                                FormatReadingSampleUnitMeasure(maxDemandActivePowerExport)
                                   ));
                }

                File.WriteAllText(pathFileName, sb.ToString());

            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void ExportTraceEnergySamples(IDeviceIdentity identity, DeviceReadingsSearchResult traceEnergySearchResult)
        {
            try
            {
                string pathFileName = BuildPathFileNameWithTitle(identity, TraceDataFilePrefix,
                                                                    traceEnergySearchResult.SearchCriteria.From ?? DateTime.MinValue,
                                                                    traceEnergySearchResult.SearchCriteria.To ?? DateTime.MinValue);


                StringBuilder sb = new StringBuilder();
                string separator = _cultureInfo.TextInfo.ListSeparator;

                string format = string.Concat("{0}", separator, "{1}", separator, "{2}", separator, "{3}", separator, "{4}",
                                                separator, "{5}", separator, "{6}", separator, "{7}", separator, "{8}",
                                                separator, "{9}", separator, "{10}", separator, "{11}", separator, "{12}",
                                                separator, "{13}", separator);

                string header = string.Format(format, "Date",
                                                       "Status",
                                                       "Active Energy Import Incremental",
                                                       "UM",
                                                       "Active Energy Export Incremental",
                                                       "UM",
                                                       "Reactive Energy QI Incremental",
                                                       "UM",
                                                       "Reactive Energy QII Incremental",
                                                       "UM",
                                                       "Reactive Energy QIII Incremental",
                                                       "UM",
                                                       "Reactive Energy QIV Incremental",
                                                       "UM");

                sb.AppendLine(header);

                Func<List<DeviceReadingSample>, DeviceReadingKind, DeviceReadingSample> GetIncrementalSample = (samples, kind) => samples.Where(x => x.Kind == kind && x.Representation == DeviceReadingRepresentation.Delta && x.Tariff == DeviceReadingTariff.All).FirstOrDefault();


                foreach (var reading in traceEnergySearchResult.Readings.OrderBy(x => x.Timestamp))
                {
                    var activeEnergyImport = GetIncrementalSample(reading.Data, DeviceReadingKind.ActiveEnergyImport);
                    var activeEnergyExport = GetIncrementalSample(reading.Data, DeviceReadingKind.ActiveEnergyExport);
                    var reactiveEnergyQI = GetIncrementalSample(reading.Data, DeviceReadingKind.ReactiveEnergyQI);
                    var reactiveEnergyQII = GetIncrementalSample(reading.Data, DeviceReadingKind.ReactiveEnergyQII);
                    var reactiveEnergyQIII = GetIncrementalSample(reading.Data, DeviceReadingKind.ReactiveEnergyQIII);
                    var reactiveEnergyQIV = GetIncrementalSample(reading.Data, DeviceReadingKind.ReactiveEnergyQIV);

                    sb.AppendLine(string.Format(_cultureInfo, format,
                                                FormatSampleDateTime(reading.Timestamp),
                                                reading.Validity.ToString(),
                                                FormatReadingSampleValue(activeEnergyImport),
                                                FormatReadingSampleUnitMeasure(activeEnergyImport),
                                                FormatReadingSampleValue(activeEnergyExport),
                                                FormatReadingSampleUnitMeasure(activeEnergyExport),
                                                FormatReadingSampleValue(reactiveEnergyQI),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQI),
                                                FormatReadingSampleValue(reactiveEnergyQII),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQII),
                                                FormatReadingSampleValue(reactiveEnergyQIII),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIII),
                                                FormatReadingSampleValue(reactiveEnergyQIV),
                                                FormatReadingSampleUnitMeasure(reactiveEnergyQIV)
                                   ));
                }

                File.WriteAllText(pathFileName, sb.ToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        private string FormatSampleDateTime(DateTime? value)
        {
            return value != null ? value.Value.ToString(DateTimeExtensions.DateTimeFormatString, _cultureInfo) : string.Empty;
        }

        private string FormatReadingSampleValue(DeviceReadingSample sample)
        {
            return sample != null ? sample.Value.ToString(_cultureInfo) : string.Empty;
        }

        private string FormatReadingSampleUnitMeasure(DeviceReadingSample sample)
        {
            return sample != null ? sample.UnitMeasure.ToString() : string.Empty;
        }

        private string BuildPathFileNameWithTitle(IDeviceIdentity identity, string title, DateTime dtFrom, DateTime dtTo)
        {
            //EVENTS_DeviceEventKind_DeviceModelName_Matricola_From_To.csv
            //BILLINGDATA_DAILY_DeviceModelName_Matricola_From_To.csv
            //BILLINGDATA_MONTHLY_DeviceModelName_Matricola_From_To.csv
            //LOADDATA_DeviceModelName_Matricola_From_To.csv

            if (dtTo == DateTime.MaxValue)
                dtTo = DateTime.Now;

            string deviceID = !identity.SerialNumber.Value.IsNullOrWhiteSpace() ? identity.SerialNumber.Value : identity.MeteringPointID.Value;
            string csvFileName = string.Format("{0}_{1}_{2}_{3}_{4}.csv",
                                                title,
                                                identity.Model.Name.ToString().Replace("_",""),
                                                deviceID,
                                                dtFrom.PackDateTimeyyyyMMddHHmmss(),
                                                dtTo.PackDateTimeyyyyMMddHHmmss());
            string csvFilePath = Path.Combine(RETIAMMSettings.Instance.ExportPath, csvFileName);
            return csvFilePath;
        }
    }
}