using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.Device.DataReadings;
using RETIAMM.WorkOrder;
using RETIAMM.BL.Devices.Readings;
using System.IO;
using RETIAMM.BL.Export;
using System.Threading;
using RETIAMM.BL.Settings;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.BL.Devices;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class DataReadingsMainForMeterViewModel : DataReadingsMainBaseViewModel
    {
        public DataReadingsMainForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.DataReadings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            IsMetrologicalEventLogToBeRead = new RETIAMMValueInfo<bool>(this, "IsMetrologicalEventLogToBeRead");
            MetrologicalEventLogBookEntriesCount = new RETIAMMValueInfo<string>(this, "MetrologicalEventLogBookEntriesCount");
            MetrologicalEventLastDateTime = new RETIAMMValueInfo<string>(this, "MetrologicalEventLastDateTime");
            HasMetrologicalEventLogResults = new RETIAMMValueInfo<bool>(this, "HasMetrologicalEventLogResults");

            IsEventLogToBeRead = new RETIAMMValueInfo<bool>(this, "IsEventLogToBeRead");
            EventLogBookEntriesCount = new RETIAMMValueInfo<string>(this, "EventLogBookEntriesCount");
            EventLogLastDateTime = new RETIAMMValueInfo<string>(this, "EventLogLastDateTime");
            HasEventLogBookResults = new RETIAMMValueInfo<bool>(this, "HasEventLogBookResults");

            IsDailyLoadProfileToBeRead = new RETIAMMValueInfo<bool>(this, "IsDailyLoadProfileToBeRead");
            DailyLoadProfileEntriesCount = new RETIAMMValueInfo<string>(this, "DailyLoadProfileEntriesCount");
            DailyLoadProfileLastDateTime = new RETIAMMValueInfo<string>(this, "DailyLoadProfileLastDateTime");
            HasDailyLoadProfileResults = new RETIAMMValueInfo<bool>(this, "HasDailyLoadProfileResults");

            IsTraceHourPressureToBeRead = new RETIAMMValueInfo<bool>(this, "IsTraceHourPressureToBeRead");
            TraceHourPressureEntriesCount = new RETIAMMValueInfo<string>(this, "TraceHourPressureEntriesCount");
            TraceHourPressureLastDateTime = new RETIAMMValueInfo<string>(this, "TraceHourPressureLastDateTime");

            HasTraceHourPressureResults = new RETIAMMValueInfo<bool>(this, "HasTraceHourPressureResults");

            IsTraceHourTempToBeRead = new RETIAMMValueInfo<bool>(this, "IsTraceHourTempToBeRead");
            TraceHourTempEntriesCount = new RETIAMMValueInfo<string>(this, "TraceHourTempEntriesCount");
            TraceHourTempLastDateTime = new RETIAMMValueInfo<string>(this, "TraceHourTempLastDateTime");
            HasTraceHourTempResults = new RETIAMMValueInfo<bool>(this, "HasTraceHourTempResults");

            IsTraceHourNonConvertedFlowToBeRead = new RETIAMMValueInfo<bool>(this, "IsTraceHourNonConvertedFlowToBeRead");
            TraceHourNonConvertedFlowEntriesCount = new RETIAMMValueInfo<string>(this, "TraceHourNonConvertedFlowEntriesCount");
            TraceHourNonConvertedFlowLastDateTime = new RETIAMMValueInfo<string>(this, "TraceHourNonConvertedFlowLastDateTime");
            HasTraceHourNonConvertedFlowResults = new RETIAMMValueInfo<bool>(this, "HasTraceHourNonConvertedFlowResults");

            IsTraceHourConvertedFlowToBeRead = new RETIAMMValueInfo<bool>(this, "IsTraceHourConvertedFlowToBeRead");
            TraceHourConvertedFlowEntriesCount = new RETIAMMValueInfo<string>(this, "TraceHourConvertedFlowEntriesCount");
            TraceHourConvertedFlowLastDateTime = new RETIAMMValueInfo<string>(this, "TraceHourConvertedFlowLastDateTime");
            HasTraceHourConvertedFlowResults = new RETIAMMValueInfo<bool>(this, "HasTraceHourConvertedFlowResults");

            StandardEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "StandardEventsDownloadedInfoEntriesCount");
            StandardEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "StandardEventsDownloadedInfoLastDateTime");
            HasStandardEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasStandardEventsDownloadedInfoResults");
            IsStandardEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsStandardEventsFromToToBeRead");
            StandardEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "StandardEventsFromToIntervalDateTimes", IsStandardEventsFromToToBeRead, UIDeviceRules.IsStandardEventSupported(WorkOrder.Device.Model));

            PowerContractEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "PowerContractEventsDownloadedInfoEntriesCount");
            PowerContractEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "PowerContractEventsDownloadedInfoLastDateTime");
            HasPowerContractEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasPowerContractEventsDownloadedInfoResults");
            IsPowerContractEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsPowerContractEventsFromToToBeRead");
            PowerContractEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "PowerContractEventsFromToIntervalDateTimes", IsPowerContractEventsFromToToBeRead, UIDeviceRules.IsPowerContractEventSupported(WorkOrder.Device.Model));

            FirmwareEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "FirmwareEventsDownloadedInfoEntriesCount");
            FirmwareEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "FirmwareEventsDownloadedInfoLastDateTime");
            HasFirmwareEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasFirmwareEventsDownloadedInfoResults");
            IsFirmwareEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsFirmwareEventsFromToToBeRead");
            FirmwareEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "FirmwareEventsFromToIntervalDateTimes", IsFirmwareEventsFromToToBeRead, UIDeviceRules.IsFirmwareEventSupported(WorkOrder.Device.Model));

            SynchronizationEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "SynchronizationEventsDownloadedInfoEntriesCount");
            SynchronizationEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "SynchronizationEventsDownloadedInfoLastDateTime");
            HasSynchronizationEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasSynchronizationEventsDownloadedInfoResults");
            IsSynchronizationEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsSynchronizationEventsFromToToBeRead");
            SynchronizationEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "SynchronizationEventsFromToIntervalDateTimes", IsSynchronizationEventsFromToToBeRead, UIDeviceRules.IsSynchronizationEventSupported(WorkOrder.Device.Model));

            ConfigurationEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "ConfigurationEventsDownloadedInfoEntriesCount");
            ConfigurationEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "ConfigurationEventsDownloadedInfoLastDateTime");
            HasConfigurationEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasConfigurationEventsDownloadedInfoResults");
            IsConfigurationEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsConfigurationEventsFromToToBeRead");
            ConfigurationEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "ConfigurationEventsFromToIntervalDateTimes", IsConfigurationEventsFromToToBeRead, UIDeviceRules.IsConfigurationEventSupported(WorkOrder.Device.Model));

            DisconnectControlEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "DisconnectControlEventsDownloadedInfoEntriesCount");
            DisconnectControlEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "DisconnectControlEventsDownloadedInfoLastDateTime");
            HasDisconnectControlEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasDisconnectControlEventsDownloadedInfoResults");
            IsDisconnectControlEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsDisconnectControlEventsFromToToBeRead");
            DisconnectControlEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "DisconnectControlEventsFromToIntervalDateTimes", IsDisconnectControlEventsFromToToBeRead, UIDeviceRules.IsDisconnectControlEventSupported(WorkOrder.Device.Model));

            PowerFailuresEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "PowerFailuresEventsDownloadedInfoEntriesCount");
            PowerFailuresEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "PowerFailuresEventsDownloadedInfoLastDateTime");
            HasPowerFailuresEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasPowerFailuresEventsDownloadedInfoResults");
            IsPowerFailuresEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsPowerFailuresEventsFromToToBeRead");
            PowerFailuresEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "PowerFailuresEventsFromToIntervalDateTimes", IsPowerFailuresEventsFromToToBeRead, UIDeviceRules.IsPowerFailuresEventSupported(WorkOrder.Device.Model));

            QualityOfServiceEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "QualityOfServiceEventsDownloadedInfoEntriesCount");
            QualityOfServiceEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "QualityOfServiceEventsDownloadedInfoLastDateTime");
            HasQualityOfServiceEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasQualityOfServiceEventsDownloadedInfoResults");
            IsQualityOfServiceEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsQualityOfServiceEventsFromToToBeRead");
            QualityOfServiceEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "QualityOfServiceEventsFromToIntervalDateTimes", IsQualityOfServiceEventsFromToToBeRead, UIDeviceRules.IsQualityOfServicesEventSupported(WorkOrder.Device.Model));

            FraudEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "FraudEventsDownloadedInfoEntriesCount");
            FraudEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "FraudEventsDownloadedInfoLastDateTime");
            HasFraudEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasFraudEventsDownloadedInfoResults");
            IsFraudEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsFraudEventsFromToToBeRead");
            FraudEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "FraudEventsFromToIntervalDateTimes", IsFraudEventsFromToToBeRead, UIDeviceRules.IsFraudEventSupported(WorkOrder.Device.Model));

            DemandManagementEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "DemandManagementEventsDownloadedInfoEntriesCount");
            DemandManagementEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "DemandManagementEventsDownloadedInfoLastDateTime");
            HasDemandManagementEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasDemandManagementEventsDownloadedInfoResults");
            IsDemandManagementEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsDemandManagementEventsFromToToBeRead");
            DemandManagementEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "DemandManagementEventsFromToIntervalDateTimes", IsDemandManagementEventsFromToToBeRead, UIDeviceRules.IsDemandManagementEventSupported(WorkOrder.Device.Model));

            CommonEventsDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "CommonEventsDownloadedInfoEntriesCount");
            CommonEventsDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "CommonEventsDownloadedInfoLastDateTime");
            HasCommonEventsDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasCommonEventsDownloadedInfoResults");
            IsCommonEventsFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsCommonEventsFromToToBeRead");
            CommonEventsFromToIntervalDateTimes = new DateTimeIntervalViewModel(this, "CommonEventsFromToIntervalDateTimes", IsCommonEventsFromToToBeRead, UIDeviceRules.IsCommonEventSupported(WorkOrder.Device.Model));

            MonthlyEnergySamplesDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "MonthlyEnergySamplesDownloadedInfoEntriesCount");
            MonthlyEnergySamplesDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "MonthlyEnergySamplesDownloadedInfoLastDateTime");
            HasMonthlyEnergySamplesDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasMonthlyEnergySamplesDownloadedInfoResults");
            IsMonthlyEnergySamplesFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsMonthlyEnergySamplesFromToToBeRead");
            MonthlyEnergySamplesFromToIntervalDates = new DateIntervalViewModel(this, "MonthlyEnergySamplesFromToIntervalDates", IsMonthlyEnergySamplesFromToToBeRead);

            TraceEnergySamplesDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "TraceEnergySamplesDownloadedInfoEntriesCount");
            TraceEnergySamplesDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "TraceEnergySamplesDownloadedInfoLastDateTime");
            HasTraceEnergySamplesDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasTraceEnergySamplesDownloadedInfoResults");
            IsTraceEnergySamplesFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsTraceEnergySamplesFromToToBeRead");
            TraceEnergySamplesDateTimeInterval = new DateTimeIntervalViewModel(this, "TraceEnergySamplesDateTimeInterval", IsTraceEnergySamplesFromToToBeRead, UIDeviceRules.IsTraceEnergySamplesFromToSupported(WorkOrder.Device.Model));

            DailyEnergySamplesDownloadedInfoEntriesCount = new RETIAMMValueInfo<string>(this, "DailyEnergySamplesDownloadedInfoEntriesCount");
            DailyEnergySamplesDownloadedInfoLastDateTime = new RETIAMMValueInfo<string>(this, "DailyEnergySamplesDownloadedInfoLastDateTime");
            HasDailyEnergySamplesDownloadedInfoResults = new RETIAMMValueInfo<bool>(this, "HasDailyEnergySamplesDownloadedInfoResults");
            IsDailyEnergySamplesFromToToBeRead = new RETIAMMValueInfo<bool>(this, "IsDailyEnergySamplesFromToToBeRead");
            DailyEnergySamplesFromToIntervalDates = new DateIntervalViewModel(this, "DailyEnergySamplesFromToIntervalDates", IsDailyEnergySamplesFromToToBeRead);

            LoadDemographicsData();

            HeaderIcon = ResourcesHelper.ImageHeaderDataReadings;
            HeaderTitle = ResourcesHelper.FindResourceString("MenuItemReadings");
        }

        protected override void SetupValidations()
        {
            IDeviceModel model = WorkOrder.Device.Model;

            StandardEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadStandardEventWithDateRangeSupported(model));
            PowerContractEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadPowerContractEventWithDateRangeSupported(model));
            FirmwareEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadFirmwareEventWithDateRangeSupported(model));
            SynchronizationEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadSynchronizationEventWithDateRangeSupported(model));
            ConfigurationEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadConfigurationEventWithDateRangeSupported(model));
            DisconnectControlEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadDisconnectControlEventWithDateRangeSupported(model));
            PowerFailuresEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadPowerFailuresEventWithDateRangeSupported(model));
            QualityOfServiceEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadQualityOfServicesEventWithDateRangeSupported(model));
            FraudEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadFraudEventWithDateRangeSupported(model));
            DemandManagementEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadDemandManagementEventWithDateRangeSupported(model));
            CommonEventsFromToIntervalDateTimes.SetupValidations(this, UIDeviceRules.IsDownloadCommonEventWithDateRangeSupported(model));
            DailyEnergySamplesFromToIntervalDates.SetupValidations(this, UIDeviceRules.IsDailyEnergySamplesSupported(model));
            MonthlyEnergySamplesFromToIntervalDates.SetupValidations(this, UIDeviceRules.IsMonthlyEnergySamplesSupported(model));
            TraceEnergySamplesDateTimeInterval.SetupValidations(this, UIDeviceRules.IsTraceEnergySamplesSupported(model));
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            IDevice device = WorkOrder.Device;
            Func<bool, string, string> buildSubTitle = (hasResults, lastDateTimeString) =>
                                                        hasResults ? string.Format("{0} {1}", ResourcesHelper.FindResourceString("UpTo"), lastDateTimeString)
                                                        : ResourcesHelper.FindResourceString("NoResultsFound");
            string dtLast;
            List<DeviceEvent> eventsList;

            Func<DeviceEventsSearchResult, DeviceEventsSearchResult> safeDeviceEventSearchResult = (searchResult) =>
                                                        searchResult != null
                                                        ? searchResult
                                                        : new DeviceEventsSearchResult();

            if (device.Model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_CTR))
            {
                HasMetrologicalEventLogResults.SetValue(device.CtrMetrologicalEvents.Value.With(x => x.Count > 0));
                MetrologicalEventLogBookEntriesCount.SetValue(device.CtrMetrologicalEvents.Value.With(x => x.Count.ToStringNullIfZero()));
                dtLast = device.CtrMetrologicalEvents.Value.With(x => x.DownloadTimeStamp.AsFormattedDateTimeString());
                MetrologicalEventLastDateTime.SetValue(buildSubTitle(HasMetrologicalEventLogResults.Value, dtLast));
            }
            else if (device.Model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_DLMS_UNITS))
            {
                HasMetrologicalEventLogResults.SetValue(device.MetrologicalEventLogBookCaptureObjects.Value.With(x => x.Count > 0));
                MetrologicalEventLogBookEntriesCount.SetValue(device.MetrologicalEventLogBookCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
                dtLast = device.MetrologicalEventLogBookCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.UnixTime.ToLocalTime().AsFormattedDateTimeString()));
                MetrologicalEventLastDateTime.SetValue(buildSubTitle(HasMetrologicalEventLogResults.Value, dtLast));
            }

            HasEventLogBookResults.SetValue(device.EventLogBookCaptureObjects.Value.With(x => x.Count > 0));
            EventLogBookEntriesCount.SetValue(device.EventLogBookCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.EventLogBookCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.UnixTime.ToLocalTime().AsFormattedDateTimeString()));
            EventLogLastDateTime.SetValue(buildSubTitle(HasEventLogBookResults.Value, dtLast));

            HasDailyLoadProfileResults.SetValue(device.DailyLoadProfileCaptureObjects.Value.With(x => x.Count > 0));
            DailyLoadProfileEntriesCount.SetValue(device.DailyLoadProfileCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.DailyLoadProfileCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.UnixTime.ToLocalTime().AsFormattedDateTimeString()));
            DailyLoadProfileLastDateTime.SetValue(buildSubTitle(HasDailyLoadProfileResults.Value, dtLast));

            HasTraceHourPressureResults.SetValue(device.TracePH.Value.With(x => x.Count > 0));
            TraceHourPressureEntriesCount.SetValue(device.TracePH.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.TracePH.Value.With(x => x.DownloadTimeStamp.AsFormattedDateTimeString());
            TraceHourPressureLastDateTime.SetValue(buildSubTitle(HasTraceHourPressureResults.Value, dtLast));

            HasTraceHourTempResults.SetValue(device.TraceTH.Value.With(x => x.Count > 0));
            TraceHourTempEntriesCount.SetValue(device.TraceTH.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.TraceTH.Value.With(x => x.DownloadTimeStamp.AsFormattedDateTimeString());
            TraceHourTempLastDateTime.SetValue(buildSubTitle(HasTraceHourTempResults.Value, dtLast));

            HasTraceHourNonConvertedFlowResults.SetValue(device.TraceQmH.Value.With(x => x.Count > 0));
            TraceHourNonConvertedFlowEntriesCount.SetValue(device.TraceQmH.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.TraceQmH.Value.With(x => x.DownloadTimeStamp.AsFormattedDateTimeString());
            TraceHourNonConvertedFlowLastDateTime.SetValue(buildSubTitle(HasTraceHourNonConvertedFlowResults.Value, dtLast));

            HasTraceHourConvertedFlowResults.SetValue(device.TraceQbH.Value.With(x => x.Count > 0));
            TraceHourConvertedFlowEntriesCount.SetValue(device.TraceQbH.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.TraceQbH.Value.With(x => x.DownloadTimeStamp.AsFormattedDateTimeString());
            TraceHourConvertedFlowLastDateTime.SetValue(buildSubTitle(HasTraceHourConvertedFlowResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.StandardEventsSearchResult.Value).Events;
            HasStandardEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            StandardEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.StandardEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            StandardEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasStandardEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.PowerContractEventsSearchResult.Value).Events;
            HasPowerContractEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            PowerContractEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.PowerContractEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            PowerContractEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasPowerContractEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.FirmwareEventsSearchResult.Value).Events;
            HasFirmwareEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            FirmwareEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.FirmwareEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            FirmwareEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasFirmwareEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.SynchronizationEventsSearchResult.Value).Events;
            HasSynchronizationEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            SynchronizationEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.SynchronizationEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            SynchronizationEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasSynchronizationEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.ConfigurationEventsSearchResult.Value).Events;
            HasConfigurationEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            ConfigurationEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.ConfigurationEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            ConfigurationEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasConfigurationEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.DisconnectControlEventsSearchResult.Value).Events;
            HasDisconnectControlEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            DisconnectControlEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.DisconnectControlEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            DisconnectControlEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasDisconnectControlEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.PowerQualityEventsSearchResult.Value).Events;
            HasPowerFailuresEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            PowerFailuresEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.PowerQualityEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            PowerFailuresEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasPowerFailuresEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.FinishedPowerQualityEventsSearchResult.Value).Events;
            HasQualityOfServiceEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            QualityOfServiceEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.FinishedPowerQualityEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            QualityOfServiceEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasQualityOfServiceEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.FraudDetectionEventsSearchResult.Value).Events;
            HasFraudEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            FraudEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.FraudDetectionEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            FraudEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasFraudEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.DemandManagementEventsSearchResult.Value).Events;
            HasDemandManagementEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            DemandManagementEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.DemandManagementEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            DemandManagementEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasDemandManagementEventsDownloadedInfoResults.Value, dtLast));

            eventsList = safeDeviceEventSearchResult(device.CommonEventsSearchResult.Value).Events;
            HasCommonEventsDownloadedInfoResults.SetValue(eventsList.With(x => x.Count > 0));
            CommonEventsDownloadedInfoEntriesCount.SetValue(eventsList.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.CommonEventsSearchResult.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            CommonEventsDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasCommonEventsDownloadedInfoResults.Value, dtLast));

            Func<DeviceReadingsSearchResult, DeviceReadingsSearchResult> safeDeviceReadingsSearchResult = (searchResult) =>
                                                      searchResult != null
                                                      ? searchResult
                                                      : new DeviceReadingsSearchResult();

            List<DeviceReading> readings;
            readings = safeDeviceReadingsSearchResult(device.MonthlyEnergySamples.Value).Readings;
            HasMonthlyEnergySamplesDownloadedInfoResults.SetValue(readings.With(x => x.Count > 0));
            MonthlyEnergySamplesDownloadedInfoEntriesCount.SetValue(readings.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.MonthlyEnergySamples.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            MonthlyEnergySamplesDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasMonthlyEnergySamplesDownloadedInfoResults.Value, dtLast));

            readings = safeDeviceReadingsSearchResult(device.TraceEnergySamples.Value).Readings;
            HasTraceEnergySamplesDownloadedInfoResults.SetValue(readings.With(x => x.Count > 0));
            TraceEnergySamplesDownloadedInfoEntriesCount.SetValue(readings.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.TraceEnergySamples.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            TraceEnergySamplesDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasTraceEnergySamplesDownloadedInfoResults.Value, dtLast));

            readings = safeDeviceReadingsSearchResult(device.DailyEnergySamples.Value).Readings;
            HasDailyEnergySamplesDownloadedInfoResults.SetValue(readings.With(x => x.Count > 0));
            DailyEnergySamplesDownloadedInfoEntriesCount.SetValue(readings.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.DailyEnergySamples.Value.With(x => x.SearchCriteria.To.AsFormattedDateTimeString());
            DailyEnergySamplesDownloadedInfoLastDateTime.SetValue(buildSubTitle(HasDailyEnergySamplesDownloadedInfoResults.Value, dtLast));

            HasResults.SetValue(HasAtLeastOneResult());

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();
        }

        public override bool InterestedToPartialResults()
        {
            return true;
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = this.Activity.ValuesForWriting;
            IDevice device = WorkOrder.Device;

            values.IsMetrologicalLogToBeDownloaded.SetValue(IsMetrologicalEventLogToBeRead.Value);
            values.IsEventLogToBeDownloaded.SetValue(IsEventLogToBeRead.Value);
            values.IsTraceHourPressureToBeDownloaded.SetValue(IsTraceHourPressureToBeRead.Value);
            values.IsTraceHourTempToBeDownloaded.SetValue(IsTraceHourTempToBeRead.Value);
            values.IsTraceHourNonConvertedFlowToBeDownloaded.SetValue(IsTraceHourNonConvertedFlowToBeRead.Value);
            values.IsTraceHourConvertedFlowToBeDownloaded.SetValue(IsTraceHourConvertedFlowToBeRead.Value);
            values.IsStandardEventsToBeDownloaded.SetValue(IsStandardEventsFromToToBeRead.Value);
            values.IsPowerContractEventsToBeDownloaded.SetValue(IsPowerContractEventsFromToToBeRead.Value);
            values.IsFirmwareEventsToBeDownloaded.SetValue(IsFirmwareEventsFromToToBeRead.Value);
            values.IsSynchronizationEventsToBeDownloaded.SetValue(IsSynchronizationEventsFromToToBeRead.Value);
            values.IsConfigurationEventsToBeDownloaded.SetValue(IsConfigurationEventsFromToToBeRead.Value);
            values.IsDisconnectControlEventsToBeDownloaded.SetValue(IsDisconnectControlEventsFromToToBeRead.Value);
            values.IsPowerFailuresEventsToBeDownloaded.SetValue(IsPowerFailuresEventsFromToToBeRead.Value);
            values.IsQualityOfServiceEventsToBeDownloaded.SetValue(IsQualityOfServiceEventsFromToToBeRead.Value);
            values.IsFraudEventsToBeDownloaded.SetValue(IsFraudEventsFromToToBeRead.Value);
            values.IsDemandManagementEventsToBeDownloaded.SetValue(IsDemandManagementEventsFromToToBeRead.Value);
            values.IsCommonEventsToBeDownloaded.SetValue(IsCommonEventsFromToToBeRead.Value);
            values.IsDailyLoadProfileToBeDownloaded.SetValue(IsDailyLoadProfileToBeRead.Value || IsDailyEnergySamplesFromToToBeRead.Value);
            values.IsMonthlyLoadProfileToBeDownloaded.SetValue(IsMonthlyEnergySamplesFromToToBeRead.Value);
            values.IsTraceLoadProfileToBeDownloaded.SetValue(IsTraceEnergySamplesFromToToBeRead.Value);

            if (values.IsStandardEventsToBeDownloaded.Value)
            {
                values.StandardEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.StandardEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = StandardEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = StandardEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsPowerContractEventsToBeDownloaded.Value)
            {
                values.PowerContractEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.PowerContractEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = PowerContractEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = PowerContractEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsFirmwareEventsToBeDownloaded.Value)
            {
                values.FirmwareEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.FirmwareEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = FirmwareEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = FirmwareEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsSynchronizationEventsToBeDownloaded.Value)
            {
                values.SynchronizationEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.SynchronizationEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = SynchronizationEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = SynchronizationEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsConfigurationEventsToBeDownloaded.Value)
            {
                values.ConfigurationEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.ConfigurationEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = ConfigurationEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = ConfigurationEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsDisconnectControlEventsToBeDownloaded.Value)
            {
                values.DisconnectControlEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.DisconnectControlEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = DisconnectControlEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = DisconnectControlEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsPowerFailuresEventsToBeDownloaded.Value)
            {
                values.PowerQualityEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.PowerQualityEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = PowerFailuresEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = PowerFailuresEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsQualityOfServiceEventsToBeDownloaded.Value)
            {
                values.FinishedPowerQualityEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.FinishedPowerQualityEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = QualityOfServiceEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = QualityOfServiceEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsFraudEventsToBeDownloaded.Value)
            {
                values.FraudDetectionEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.FraudDetectionEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = FraudEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = FraudEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsDemandManagementEventsToBeDownloaded.Value)
            {
                values.DemandManagementEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.DemandManagementEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = DemandManagementEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = DemandManagementEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsCommonEventsToBeDownloaded.Value)
            {
                values.CommonEventsSearchResult.SetValue(new DeviceEventsSearchResult());
                values.CommonEventsSearchResult.Value.SearchCriteria.GetValuesFrom(new DeviceEventsSearchCriteria() { From = CommonEventsFromToIntervalDateTimes.BeginDateTime.FullDateTime, To = CommonEventsFromToIntervalDateTimes.EndDateTime.FullDateTime });
            }

            if (values.IsDailyLoadProfileToBeDownloaded.Value)
            {
                values.DailyEnergySamples.SetValue(new DeviceReadingsSearchResult());
                values.DailyEnergySamples.Value.SearchCriteria.GetValuesFrom(new DeviceReadingsSearchCriteria() { From = DailyEnergySamplesFromToIntervalDates.From.Value, To = DailyEnergySamplesFromToIntervalDates.To.Value });
            }

            if (values.IsMonthlyLoadProfileToBeDownloaded.Value)
            {
                values.MonthlyEnergySamples.SetValue(new DeviceReadingsSearchResult());
                values.MonthlyEnergySamples.Value.SearchCriteria.GetValuesFrom(new DeviceReadingsSearchCriteria() { From = MonthlyEnergySamplesFromToIntervalDates.From.Value, To = MonthlyEnergySamplesFromToIntervalDates.To.Value });
            }

            if (values.IsTraceLoadProfileToBeDownloaded.Value)
            {
                values.TraceEnergySamples.SetValue(new DeviceReadingsSearchResult());
                values.TraceEnergySamples.Value.SearchCriteria.GetValuesFrom(new DeviceReadingsSearchCriteria() { From = TraceEnergySamplesDateTimeInterval.BeginDateTime.FullDateTime, To = TraceEnergySamplesDateTimeInterval.EndDateTime.FullDateTime });
            }
        }

        public override void OnAfterExecute()
        {
            base.OnAfterExecute();

            //if (CFGNEGDB.IsDataReadingsModuleEnabled(App.UserContext.IDN))
            //{
              //  SaveDataInDB();
            //}

        }

        protected override void OnDeviceContentChanged()
        {
            try
            {
                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override bool CanProceed()
        {
            return IsMetrologicalEventLogToBeRead.Value
                 || IsEventLogToBeRead.Value
                 || IsDailyLoadProfileToBeRead.Value
                 || IsTraceHourPressureToBeRead.Value
                 || IsTraceHourTempToBeRead.Value
                 || IsTraceHourNonConvertedFlowToBeRead.Value
                 || IsTraceHourConvertedFlowToBeRead.Value
                 || IsStandardEventsFromToToBeRead.Value
                 || IsPowerContractEventsFromToToBeRead.Value
                 || IsFirmwareEventsFromToToBeRead.Value
                 || IsSynchronizationEventsFromToToBeRead.Value
                 || IsConfigurationEventsFromToToBeRead.Value
                 || IsDisconnectControlEventsFromToToBeRead.Value
                 || IsPowerFailuresEventsFromToToBeRead.Value
                 || IsQualityOfServiceEventsFromToToBeRead.Value
                 || IsFraudEventsFromToToBeRead.Value
                 || IsDemandManagementEventsFromToToBeRead.Value
                 || IsCommonEventsFromToToBeRead.Value
                 || IsDailyEnergySamplesFromToToBeRead.Value
                 || IsMonthlyEnergySamplesFromToToBeRead.Value
                 || IsTraceEnergySamplesFromToToBeRead.Value;
        }

        public RETIAMMValueInfo<bool> IsMetrologicalEventLogToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> MetrologicalEventLogBookEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> MetrologicalEventLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasMetrologicalEventLogResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsEventLogToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> EventLogBookEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> EventLogLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasEventLogBookResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsDailyLoadProfileToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> DailyLoadProfileEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> DailyLoadProfileLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasDailyLoadProfileResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsTraceHourConvertedFlowToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourConvertedFlowEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourConvertedFlowLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasTraceHourConvertedFlowResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsTraceHourNonConvertedFlowToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourNonConvertedFlowEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourNonConvertedFlowLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasTraceHourNonConvertedFlowResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsTraceHourTempToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourTempEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourTempLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasTraceHourTempResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsTraceHourPressureToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourPressureEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> TraceHourPressureLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasTraceHourPressureResults { get; protected set; }

        public RelayCommand ShowTraceHourPressureCommand { get; protected set; }

        public RelayCommand ShowTraceHourNonConvertedFlowCommand { get; protected set; }

        public RelayCommand ShowTraceHourConvertedFlowCommand { get; protected set; }

        public RelayCommand ShowTraceHourTempCommand { get; protected set; }

        public RelayCommand ShowCtrMetrologicalEventsCommand { get; protected set; }
        public RelayCommand ShowMetrologicalEventLogCommand { get; protected set; }

        public RelayCommand ShowEventLogViewCommand { get; protected set; }

        public RelayCommand ShowDailyLoadProfileViewCommand { get; protected set; }

        public RelayCommand ShowStandardEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowPowerContractEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowFirmwareEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowSynchronizationEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowConfigurationEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowDisconnectControlEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowPowerFailuresEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowQualityOfServiceEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowFraudEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowDemandManagementEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowCommonEventsDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowDailyEnergySamplesDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowMonthlyEnergySamplesDownloadedInfoCommand { get; protected set; }

        public RelayCommand ShowTraceEnergySamplesDownloadedInfoCommand { get; protected set; }

        public RelayCommand ExportToCsvCommand { get; protected set; }

        public RETIAMMValueInfo<string> StandardEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> StandardEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasStandardEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsStandardEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel StandardEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> PowerContractEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> PowerContractEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasPowerContractEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsPowerContractEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel PowerContractEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> FirmwareEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> FirmwareEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasFirmwareEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsFirmwareEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel FirmwareEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> SynchronizationEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> SynchronizationEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasSynchronizationEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsSynchronizationEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel SynchronizationEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> ConfigurationEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> ConfigurationEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasConfigurationEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsConfigurationEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel ConfigurationEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> DisconnectControlEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> DisconnectControlEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasDisconnectControlEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsDisconnectControlEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel DisconnectControlEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> PowerFailuresEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> PowerFailuresEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasPowerFailuresEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsPowerFailuresEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel PowerFailuresEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> QualityOfServiceEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> QualityOfServiceEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasQualityOfServiceEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsQualityOfServiceEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel QualityOfServiceEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> FraudEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> FraudEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasFraudEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsFraudEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel FraudEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> DemandManagementEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> DemandManagementEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasDemandManagementEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsDemandManagementEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel DemandManagementEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> CommonEventsDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> CommonEventsDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasCommonEventsDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsCommonEventsFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel CommonEventsFromToIntervalDateTimes { get; protected set; }

        public RETIAMMValueInfo<string> DailyEnergySamplesDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> DailyEnergySamplesDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasDailyEnergySamplesDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsDailyEnergySamplesFromToToBeRead { get; protected set; }
        public DateIntervalViewModel DailyEnergySamplesFromToIntervalDates { get; protected set; }

        public RETIAMMValueInfo<string> MonthlyEnergySamplesDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> MonthlyEnergySamplesDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasMonthlyEnergySamplesDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsMonthlyEnergySamplesFromToToBeRead { get; protected set; }
        public DateIntervalViewModel MonthlyEnergySamplesFromToIntervalDates { get; protected set; }

        public RETIAMMValueInfo<string> TraceEnergySamplesDownloadedInfoEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> TraceEnergySamplesDownloadedInfoLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasTraceEnergySamplesDownloadedInfoResults { get; protected set; }
        public RETIAMMValueInfo<bool> IsTraceEnergySamplesFromToToBeRead { get; protected set; }
        public DateTimeIntervalViewModel TraceEnergySamplesDateTimeInterval { get; protected set; }

        public void ShowCtrMetrologicalEventsView()
        {
            try
            {
                using (CtrMetrologicalEventsViewModel vmCTRMetrologicalEvent = new CtrMetrologicalEventsViewModel(null, null, this.WorkOrder))
                {
                    WindowHelper.ShowDialog<CtrMetrologicalEventsView, CtrMetrologicalEventsViewModel>(vmCTRMetrologicalEvent);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowMetrologicalEventLogView()
        {
            try
            {
                using (MetrologicalEventLogViewModel vmMetrologicalEventLog = new MetrologicalEventLogViewModel(null, null, this.WorkOrder))
                {
                    WindowHelper.ShowDialog<MetrologicalEventLogView, MetrologicalEventLogViewModel>(vmMetrologicalEventLog);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowEventLogView()
        {
            try
            {
                using (EventLogViewModel vmEventLog = new EventLogViewModel(null, null, this.WorkOrder))
                {
                    WindowHelper.ShowDialog<EventLogView, EventLogViewModel>(vmEventLog);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowDailyLoadProfileView()
        {
            try
            {
                using (DailyLoadProfileViewModel vmDailyLoadProfile = new DailyLoadProfileViewModel(null, null, this.WorkOrder))
                {
                    WindowHelper.ShowDialog<DailyLoadProfileReadingsView, DailyLoadProfileViewModel>(vmDailyLoadProfile);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
        public void ShowTraceHourPressureView()
        {
            try
            {
                using (MeterTraceViewModel vmDownloadedMeterTrace = new MeterTraceViewModel(null, null, ReadingMeterTraceKind.TracePH, this.WorkOrder.Device.TracePH.Value))
                {
                    vmDownloadedMeterTrace.HeaderTitle = ResourcesHelper.FindResourceString("TracePressioneOraria");
                    WindowHelper.ShowDialog<MeterTraceView, MeterTraceViewModel>(vmDownloadedMeterTrace);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowTraceHourNonConvertedFlowView()
        {
            try
            {
                using (MeterTraceViewModel vmDownloadedMeterTrace = new MeterTraceViewModel(null, null, ReadingMeterTraceKind.TraceQmH, this.WorkOrder.Device.TraceQmH.Value))
                {
                    vmDownloadedMeterTrace.HeaderTitle = ResourcesHelper.FindResourceString("TraceQMOraria");
                    WindowHelper.ShowDialog<MeterTraceView, MeterTraceViewModel>(vmDownloadedMeterTrace);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowTraceHourConvertedFlowView()
        {
            try
            {
                using (MeterTraceViewModel vmDownloadedMeterTrace = new MeterTraceViewModel(null, null, ReadingMeterTraceKind.TraceQbH, this.WorkOrder.Device.TraceQbH.Value))
                {
                    vmDownloadedMeterTrace.HeaderTitle = ResourcesHelper.FindResourceString("TraceQBOraria");
                    WindowHelper.ShowDialog<MeterTraceView, MeterTraceViewModel>(vmDownloadedMeterTrace);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowTraceHourTempView()
        {
            try
            {
                using (MeterTraceViewModel vmDownloadedMeterTrace = new MeterTraceViewModel(null, null, ReadingMeterTraceKind.TraceTH, this.WorkOrder.Device.TraceTH.Value))
                {
                    vmDownloadedMeterTrace.HeaderTitle = ResourcesHelper.FindResourceString("TraceTemperaturaOraria");
                    WindowHelper.ShowDialog<MeterTraceView, MeterTraceViewModel>(vmDownloadedMeterTrace);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowDeviceEventLogView(string headerTitleResourceKey, DeviceEventKind deviceEventKind, List<DeviceEvent> deviceEvents)
        {
            try
            {
                using (DeviceEventLogViewModel vmDeviceEvent = new DeviceEventLogViewModel(WorkOrder.Device.Model, null, null, deviceEventKind, deviceEvents))
                {
                    vmDeviceEvent.HeaderTitle = ResourcesHelper.FindResourceString(headerTitleResourceKey);
                    WindowHelper.ShowDialog<DeviceEventLogView, DeviceEventLogViewModel>(vmDeviceEvent);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ShowDailyEnergySamplesView()
        {
            try
            {
                using (DeviceReadingsViewModel vmDeviceReading = new DeviceReadingsViewModel(this, "DailyEnergySamples", WorkOrder, WorkOrder.Device.DailyEnergySamples.Value.Readings))
                {
                    vmDeviceReading.HeaderTitle = ResourcesHelper.FindResourceString("DailyEnergySamples");
                    WindowHelper.ShowDialog<DeviceReadingsView, DeviceReadingsViewModel>(vmDeviceReading);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ShowMonthlyEnergySamplesView()
        {
            try
            {
                using (DeviceReadingsViewModel vmDeviceReading = new DeviceReadingsViewModel(this, "MonthlyEnergySamples", WorkOrder, WorkOrder.Device.MonthlyEnergySamples.Value.Readings))
                {
                    vmDeviceReading.HeaderTitle = ResourcesHelper.FindResourceString("MonthlyEnergySamples");
                    WindowHelper.ShowDialog<DeviceReadingsView, DeviceReadingsViewModel>(vmDeviceReading);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ShowTraceEnergySamplesView()
        {
            try
            {
                using (DeviceReadingsViewModel vmDeviceReading = new DeviceReadingsViewModel(this, "TraceEnergySamples", WorkOrder, WorkOrder.Device.TraceEnergySamples.Value.Readings))
                {
                    vmDeviceReading.HeaderTitle = ResourcesHelper.FindResourceString("TraceEnergySamples");
                    WindowHelper.ShowDialog<DeviceReadingsView, DeviceReadingsViewModel>(vmDeviceReading);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void SaveDataInDB()
        {
            try
            {
                //TODO: togliere quando ci sarà la gestione nel db
                if (CanExecuteExportToCsv())
                    ExportToCsv(false);
                
                IDevice device = WorkOrder.Device;

                DataReadingsDB dataDB = new DataReadingsDB();
                if (IsStandardEventsFromToToBeRead.Value && HasStandardEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.StandardEventsSearchResult.Value);

                if (IsPowerContractEventsFromToToBeRead.Value && HasPowerContractEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.PowerContractEventsSearchResult.Value);

                if (IsFirmwareEventsFromToToBeRead.Value && HasFirmwareEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.FirmwareEventsSearchResult.Value);

                if (IsSynchronizationEventsFromToToBeRead.Value && HasSynchronizationEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.SynchronizationEventsSearchResult.Value);

                if (IsConfigurationEventsFromToToBeRead.Value && HasConfigurationEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.ConfigurationEventsSearchResult.Value);

                if (IsDisconnectControlEventsFromToToBeRead.Value && HasDisconnectControlEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.DisconnectControlEventsSearchResult.Value);

                if (IsPowerFailuresEventsFromToToBeRead.Value && HasPowerFailuresEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.PowerQualityEventsSearchResult.Value);

                if (IsQualityOfServiceEventsFromToToBeRead.Value && HasQualityOfServiceEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.FinishedPowerQualityEventsSearchResult.Value);

                if (IsFraudEventsFromToToBeRead.Value && HasFraudEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.FraudDetectionEventsSearchResult.Value);

                if (IsDemandManagementEventsFromToToBeRead.Value && HasDemandManagementEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.DemandManagementEventsSearchResult.Value);

                if (IsCommonEventsFromToToBeRead.Value && HasCommonEventsDownloadedInfoResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, device.CommonEventsSearchResult.Value);

                if (IsMetrologicalEventLogToBeRead.Value && HasMetrologicalEventLogResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, null); //convertire in DeviceEventsSearchResult

                if (IsEventLogToBeRead.Value && HasEventLogBookResults.Value)
                    dataDB.SaveDeviceEvents(WorkOrder.Device, null); //convertire in DeviceEventsSearchResult

                if (IsDailyLoadProfileToBeRead.Value && HasDailyLoadProfileResults.Value)
                    dataDB.SaveDeviceReadings(WorkOrder.Device, null); //convertire in DeviceReadingsSearchResult

                if (IsDailyEnergySamplesFromToToBeRead.Value && HasDailyEnergySamplesDownloadedInfoResults.Value)
                    dataDB.SaveDeviceReadings(WorkOrder.Device, WorkOrder.Device.DailyEnergySamples.Value);

                if (IsMonthlyEnergySamplesFromToToBeRead.Value && HasMonthlyEnergySamplesDownloadedInfoResults.Value)
                    dataDB.SaveDeviceReadings(WorkOrder.Device, WorkOrder.Device.MonthlyEnergySamples.Value);

                if (IsTraceEnergySamplesFromToToBeRead.Value && HasTraceEnergySamplesDownloadedInfoResults.Value)
                    dataDB.SaveDeviceReadings(WorkOrder.Device, WorkOrder.Device.TraceEnergySamples.Value);

            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }

        }

        public void ExportToCsv(bool showResult)
        {
            try
            {
                IDevice device = WorkOrder.Device;

                DataReadingsCsvExporter csvExporter = new DataReadingsCsvExporter(Thread.CurrentThread.CurrentUICulture);
                if (HasStandardEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.Standard, device.StandardEventsSearchResult.Value);

                if (HasPowerContractEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.PowerContract, device.PowerContractEventsSearchResult.Value);

                if (HasFirmwareEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.Firmware, device.FirmwareEventsSearchResult.Value);

                if (HasSynchronizationEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.Synchronization, device.SynchronizationEventsSearchResult.Value);

                if (HasConfigurationEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.Configuration, device.ConfigurationEventsSearchResult.Value);

                if (HasDisconnectControlEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.DisconnectControl, device.DisconnectControlEventsSearchResult.Value);

                if (HasPowerFailuresEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.PowerFailures, device.PowerQualityEventsSearchResult.Value);

                if (HasQualityOfServiceEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.QualityOfService, device.FinishedPowerQualityEventsSearchResult.Value);

                if (HasFraudEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.Fraud, device.FraudDetectionEventsSearchResult.Value);

                if (HasDemandManagementEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.DemandManagement, device.DemandManagementEventsSearchResult.Value);

                if (HasCommonEventsDownloadedInfoResults.Value)
                    csvExporter.ExportDeviceEvents(WorkOrder.Device, DeviceEventKind.Common, device.CommonEventsSearchResult.Value);

                if (HasMetrologicalEventLogResults.Value)
                {
                    if (device.MetrologicalEventLogBookCaptureObjects.Value != null)
                        csvExporter.ExportMetrologicalLogBooks(WorkOrder.Device, device.MetrologicalEventLogBookCaptureObjects.Value);
                    else if (device.CtrMetrologicalEvents.Value != null)
                        csvExporter.ExportMetrologicalLogBooks(WorkOrder.Device, device.CtrMetrologicalEvents.Value, device.Model.Name);
                }                   

                if (HasEventLogBookResults.Value)
                    csvExporter.ExportEventLogBooks(WorkOrder.Device, device.EventLogBookCaptureObjects.Value);

                if (HasDailyLoadProfileResults.Value)
                    csvExporter.ExportDailyLoadProfiles(WorkOrder.Device, device.DailyLoadProfileCaptureObjects.Value);

                if (HasDailyEnergySamplesDownloadedInfoResults.Value)
                    csvExporter.ExportDailyEnergySamples(WorkOrder.Device, device.DailyEnergySamples.Value);

                if (HasMonthlyEnergySamplesDownloadedInfoResults.Value)
                    csvExporter.ExportMonthlyEnergySamples(WorkOrder.Device, device.MonthlyEnergySamples.Value);

                if (HasTraceEnergySamplesDownloadedInfoResults.Value)
                    csvExporter.ExportTraceEnergySamples(WorkOrder.Device, device.TraceEnergySamples.Value);

                if (showResult)
                    MessageBoxFolderOpener.Show(App.Current.MainWindow, string.Format(ResourcesHelper.FindResourceString("CsvExportCompletedWithPath"), App.Settings.ExportPath), null, App.Settings.ExportPath);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override bool HasAtLeastOneResult()
        {
            return HasMetrologicalEventLogResults.Value
                    || HasEventLogBookResults.Value
                    || HasDailyLoadProfileResults.Value
                    || HasTraceHourPressureResults.Value
                     || HasTraceHourTempResults.Value
                     || HasTraceHourNonConvertedFlowResults.Value
                     || HasTraceHourConvertedFlowResults.Value
                     || HasStandardEventsDownloadedInfoResults.Value
                     || HasPowerContractEventsDownloadedInfoResults.Value
                     || HasFirmwareEventsDownloadedInfoResults.Value
                     || HasSynchronizationEventsDownloadedInfoResults.Value
                     || HasConfigurationEventsDownloadedInfoResults.Value
                     || HasDisconnectControlEventsDownloadedInfoResults.Value
                     || HasPowerFailuresEventsDownloadedInfoResults.Value
                     || HasQualityOfServiceEventsDownloadedInfoResults.Value
                     || HasFraudEventsDownloadedInfoResults.Value
                     || HasDemandManagementEventsDownloadedInfoResults.Value
                     || HasCommonEventsDownloadedInfoResults.Value
                     || HasDailyEnergySamplesDownloadedInfoResults.Value
                     || HasMonthlyEnergySamplesDownloadedInfoResults.Value
                     || HasTraceEnergySamplesDownloadedInfoResults.Value;
        }

        private bool CanExecuteExportToCsv()
        {
            return HasAtLeastOneResult();
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ShowMetrologicalEventLogCommand = new RelayCommand(() => ShowMetrologicalEventLogView(), () => HasMetrologicalEventLogResults.Value);
            ShowCtrMetrologicalEventsCommand = new RelayCommand(() => ShowCtrMetrologicalEventsView(), () => HasMetrologicalEventLogResults.Value);
            ShowEventLogViewCommand = new RelayCommand(() => ShowEventLogView(), () => HasEventLogBookResults.Value);
            ShowDailyLoadProfileViewCommand = new RelayCommand(() => ShowDailyLoadProfileView(), () => HasDailyLoadProfileResults.Value);

            ShowTraceHourPressureCommand = new RelayCommand(() => ShowTraceHourPressureView(), () => HasTraceHourPressureResults.Value);
            ShowTraceHourNonConvertedFlowCommand = new RelayCommand(() => ShowTraceHourNonConvertedFlowView(), () => HasTraceHourNonConvertedFlowResults.Value);
            ShowTraceHourConvertedFlowCommand = new RelayCommand(() => ShowTraceHourConvertedFlowView(), () => HasTraceHourConvertedFlowResults.Value);
            ShowTraceHourTempCommand = new RelayCommand(() => ShowTraceHourTempView(), () => HasTraceHourTempResults.Value);

            ShowStandardEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("StandardEvents", DeviceEventKind.Standard,
                WorkOrder.Device.StandardEventsSearchResult.Value.Events), () => HasStandardEventsDownloadedInfoResults.Value);
            ShowPowerContractEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("PowerContractEvents", DeviceEventKind.PowerContract,
                WorkOrder.Device.PowerContractEventsSearchResult.Value.Events), () => HasPowerContractEventsDownloadedInfoResults.Value);
            ShowFirmwareEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("FirmwareEvents", DeviceEventKind.Firmware,
                WorkOrder.Device.FirmwareEventsSearchResult.Value.Events), () => HasFirmwareEventsDownloadedInfoResults.Value);
            ShowSynchronizationEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("SynchronizationEvents", DeviceEventKind.Synchronization,
                WorkOrder.Device.SynchronizationEventsSearchResult.Value.Events), () => HasSynchronizationEventsDownloadedInfoResults.Value);
            ShowConfigurationEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("ConfigurationEvents", DeviceEventKind.Configuration,
                WorkOrder.Device.ConfigurationEventsSearchResult.Value.Events), () => HasConfigurationEventsDownloadedInfoResults.Value);
            ShowDisconnectControlEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("DisconnectControlEvents", DeviceEventKind.DisconnectControl,
                WorkOrder.Device.DisconnectControlEventsSearchResult.Value.Events), () => HasDisconnectControlEventsDownloadedInfoResults.Value);
            ShowPowerFailuresEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("PowerFailuresEvents", DeviceEventKind.PowerFailures,
                WorkOrder.Device.PowerQualityEventsSearchResult.Value.Events), () => HasPowerFailuresEventsDownloadedInfoResults.Value);
            ShowQualityOfServiceEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("QualityOfServiceEvents", DeviceEventKind.QualityOfService,
                WorkOrder.Device.FinishedPowerQualityEventsSearchResult.Value.Events), () => HasQualityOfServiceEventsDownloadedInfoResults.Value);
            ShowFraudEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("FraudEvents", DeviceEventKind.Fraud,
                WorkOrder.Device.FraudDetectionEventsSearchResult.Value.Events), () => HasFraudEventsDownloadedInfoResults.Value);
            ShowDemandManagementEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("DemandManagementEvents", DeviceEventKind.DemandManagement,
                WorkOrder.Device.DemandManagementEventsSearchResult.Value.Events), () => HasDemandManagementEventsDownloadedInfoResults.Value);
            ShowCommonEventsDownloadedInfoCommand = new RelayCommand(() => ShowDeviceEventLogView("CommonEvents", DeviceEventKind.Common,
                WorkOrder.Device.CommonEventsSearchResult.Value.Events), () => HasCommonEventsDownloadedInfoResults.Value);

            ShowDailyEnergySamplesDownloadedInfoCommand = new RelayCommand(() => ShowDailyEnergySamplesView(), () => HasDailyEnergySamplesDownloadedInfoResults.Value);
            ShowMonthlyEnergySamplesDownloadedInfoCommand = new RelayCommand(() => ShowMonthlyEnergySamplesView(), () => HasMonthlyEnergySamplesDownloadedInfoResults.Value);
            ShowTraceEnergySamplesDownloadedInfoCommand = new RelayCommand(() => ShowTraceEnergySamplesView(), () => HasTraceEnergySamplesDownloadedInfoResults.Value);

            ExportToCsvCommand = new RelayCommand(() => ExportToCsv(true), () => CanExecuteExportToCsv());
        }
    }
}