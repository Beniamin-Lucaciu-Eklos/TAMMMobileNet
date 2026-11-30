using DBEnum;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;

namespace RETIAMM.Common.Helpers
{
    public static class ObservableCollectionsHelper
    {
        public static KvpStringObservableCollection UITimezones()
        {
            Func<KnownTimeZoneValues, string> getDisplayName = x => TimeZoneInfo.FindSystemTimeZoneById(DBEnum<KnownTimeZoneValues>.GetDBDescription(x, DBEnum<KnownTimeZoneValues>.GetDBValue(x))).With(y => y.DisplayName);
            IEnumerable<KVStringPair> timezones = DBEnum<KnownTimeZoneValues>.GetConstants().Select(x => new KVStringPair(DBEnum<KnownTimeZoneValues>.GetDBValue(x), getDisplayName(x)));
            return new KvpStringObservableCollection(timezones);
        }

        public static KvpStringObservableCollection UIAffiliationModalities()
        {
            IEnumerable<KVStringPair> modalities = DBEnum<PM1AffiliationModality>.GetConstants()
                                                .Select(x => new KVStringPair(DBEnum<PM1AffiliationModality>.GetDBValue(x), ContractsResources.GetLocalizedDBDescription(x)));
            return new KvpStringObservableCollection(modalities);
        }

        public static KvpStringObservableCollection UICloneConfigurationModes()
        {

            IEnumerable<KVStringPair> cloneConfigurationModes = DBEnum<CloneConfigurationMode>.GetConstants()
                                                .Select(x => new KVStringPair(DBEnum<CloneConfigurationMode>.GetDBValue(x), ContractsResources.GetLocalizedDBDescription(x)));
            return new KvpStringObservableCollection(cloneConfigurationModes);
        }

        public static ObservableCollectionEx<KVPair<NetworkCommunicationProtocols, string>> UINetworkCommunicationProtocols(params NetworkCommunicationProtocols[] networkCommunicationProtocols)
        {
            if (networkCommunicationProtocols == null)
                return UINetworkCommunicationProtocols(DBEnum<NetworkCommunicationProtocols>.GetConstants());
            else
                return UINetworkCommunicationProtocols(networkCommunicationProtocols.ToList());
        }

        private static ObservableCollectionEx<KVPair<NetworkCommunicationProtocols, string>> UINetworkCommunicationProtocols(IEnumerable<NetworkCommunicationProtocols> networkCommunicationProtocolConstants)
        {
            IEnumerable<KVPair<NetworkCommunicationProtocols, string>> networkCommunicationProtocols =
                networkCommunicationProtocolConstants
                .Select(x => new KVPair<NetworkCommunicationProtocols, string>(x, ContractsResources.GetLocalizedDBDescription(x)));

            return new ObservableCollectionEx<KVPair<NetworkCommunicationProtocols, string>>(networkCommunicationProtocols);
        }

        public static ObservableCollectionEx<KVPair<TimeSpan?, string>> UIStartOfConventionalGasDays(TimeSpan? additionalEntry)
        {
            ObservableCollectionEx<KVPair<TimeSpan?, string>> startOfConventionGasDays = new ObservableCollectionEx<KVPair<TimeSpan?, string>>();

            Action<TimeSpan?, string> addUIStartOfConventionalGasDay = new Action<TimeSpan?, string>((ts, mask) =>
            {
                startOfConventionGasDays.Add(new KVPair<TimeSpan?, string>(ts, string.Format(mask, ts.FormatAsUITime())));
            });

            addUIStartOfConventionalGasDay(new TimeSpan(6, 0, 0), ResourcesHelper.FindResourceString("StartOfConventionalGasDayForItalyMask"));
            addUIStartOfConventionalGasDay(TimeSpan.Zero, ResourcesHelper.FindResourceString("StartOfConventionalGasDayForStandardMask"));
            addUIStartOfConventionalGasDay(new TimeSpan(7, 0, 0), ResourcesHelper.FindResourceString("StartOfConventionalGasDayForUkraineMask"));

            if (additionalEntry != null && !startOfConventionGasDays.Any(x => x.Key.PackTimeHHmm() == additionalEntry.PackTimeHHmm()))
            {
                addUIStartOfConventionalGasDay(additionalEntry, ResourcesHelper.FindResourceString("StartOfConventionalGasDayForCustomMask"));
            }

            return startOfConventionGasDays;
        }

        public static KvpStringObservableCollection UIDeviceAssociationTypes(IEnumerable<DeviceAssociationType> associationTypes)
        {
            IEnumerable<KVStringPair> associationTypesPairs = associationTypes.Select(x => new KVStringPair(DBEnum<DeviceAssociationType>.GetDBValue(x), ContractsResources.GetLocalizedDBDescription(x)));
            return new KvpStringObservableCollection(associationTypesPairs);
        }

        public static ObservableCollectionEx<KVPair<IDeviceModel, string>> UIDeviceModels(IEnumerable<IDeviceModel> models)
        {
            ObservableCollectionEx<KVPair<IDeviceModel, string>> uiModels = new ObservableCollectionEx<KVPair<IDeviceModel, string>>();

            foreach (IDeviceModel model in models)
            {
                uiModels.Add(new KVPair<IDeviceModel, string>(model, ContractsResources.GetLocalizedDeviceModelName(model.Name)));
            }

            return uiModels;
        }

        public static ObservableCollectionEx<KVPair<MiniDLAddressTypes, string>> UIMiniDLAddressTypes()
        {
            IEnumerable<KVPair<MiniDLAddressTypes, string>> addressTypes = DBEnum<MiniDLAddressTypes>.GetConstants()
                                                        .Select(x => new KVPair<MiniDLAddressTypes, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLAddressTypes, string>>(addressTypes);
        }

        public static KvpStringObservableCollection UIMiniDLAlarmTypes()
        {
            IEnumerable<KVStringPair> MiniDLAlarmTypes = DBEnum<MiniDLAlarmTypes>.GetConstants()
                .Select(x => new KVStringPair(DBEnum<MiniDLAlarmTypes>.GetDBValue(x), ContractsResources.GetLocalizedDBDescription(x)));
            return new KvpStringObservableCollection(MiniDLAlarmTypes);
        }

        public static KvpStringObservableCollection UIEMiniDLRetryStrategies()
        {
            IEnumerable<KVStringPair> EMiniDLRetryStrategies = DBEnum<EMiniDLRetryStrategies>.GetConstants()
                .Select(x => new KVStringPair(DBEnum<EMiniDLRetryStrategies>.GetDBValue(x), ContractsResources.GetLocalizedDBDescription(x)));
            return new KvpStringObservableCollection(EMiniDLRetryStrategies);
        }

        public static KvpStringObservableCollection UICommunicationTypes()
        {
            IEnumerable<KVStringPair> communicationTypes = DBEnum<CommunicationTypes>.GetConstants()
                                                            .Select(x => new KVStringPair(DBEnum<CommunicationTypes>.GetDBValue(x), ContractsResources.GetLocalizedDBDescription(x)));
            return new KvpStringObservableCollection(communicationTypes);
        }

        public static ObservableCollectionEx<KVPair<MiniDLLoggingTypes, string>> UIMiniDLLoggingTypes()
        {
            IEnumerable<KVPair<MiniDLLoggingTypes, string>> MiniDLLoggingTypess = DBEnum<MiniDLLoggingTypes>.GetConstants()
                .Select(x => new KVPair<MiniDLLoggingTypes, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLLoggingTypes, string>>(MiniDLLoggingTypess);
        }

        public static ObservableCollectionEx<KVPair<MiniDLLoggingStrategies, string>> UIMiniDLLoggingStrategies()
        {
            IEnumerable<KVPair<MiniDLLoggingStrategies, string>> miniDLLoggingStrategies = DBEnum<MiniDLLoggingStrategies>.GetConstants()
                 .Select(x => new KVPair<MiniDLLoggingStrategies, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLLoggingStrategies, string>>(miniDLLoggingStrategies);
        }

        public static ObservableCollectionEx<KVPair<MiniDLLogParametersValues, string>> UIMiniDLLogParametersValues()
        {
            IEnumerable<KVPair<MiniDLLogParametersValues, string>> miniDLLogParametersValues = DBEnum<MiniDLLogParametersValues>.GetConstants()
                .Select(x => new KVPair<MiniDLLogParametersValues, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLLogParametersValues, string>>(miniDLLogParametersValues);
        }

        public static ObservableCollectionEx<KVPair<BatteryTypes, string>> UIBatteryTypes()
        {
            IEnumerable<KVPair<BatteryTypes, string>> batteryTypesEntries = DBEnum<BatteryTypes>.GetConstants()
                                                                            .Select(x => new KVPair<BatteryTypes, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<BatteryTypes, string>>(batteryTypesEntries);
        }

        public static ObservableCollectionEx<KVPair<Batteries, string>> UIBatteries(params Batteries[] batteries)
        {
            IEnumerable<KVPair<Batteries, string>> outputBatteries = batteries
                .Select(x => new KVPair<Batteries, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<Batteries, string>>(outputBatteries);
        }

        public static ObservableCollectionEx<KVPair<Batteries, string>> UIBatteries(List<Batteries> batteries)
        {
            IEnumerable<KVPair<Batteries, string>> outputBatteries = batteries
                .Select(x => new KVPair<Batteries, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<Batteries, string>>(outputBatteries);
        }

        public static ObservableCollectionEx<KVPair<MiniDLDigitalInputAlarmTypes, string>> UIMiniDLDigitalInputAlarmTypes()
        {
            IEnumerable<KVPair<MiniDLDigitalInputAlarmTypes, string>> digitalInputAlarmTypes = DBEnum<MiniDLDigitalInputAlarmTypes>.GetConstants()
                                                .Select(x => new KVPair<MiniDLDigitalInputAlarmTypes, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLDigitalInputAlarmTypes, string>>(digitalInputAlarmTypes);
        }

        public static ObservableCollectionEx<KVPair<MiniDLDigitalOutputPrescalers, string>> UIMiniDLDigitalOutputPrescalers()
        {
            IEnumerable<KVPair<MiniDLDigitalOutputPrescalers, string>> digitalOutputPrescalers = DBEnum<MiniDLDigitalOutputPrescalers>.GetConstants()
                                                .Select(x => new KVPair<MiniDLDigitalOutputPrescalers, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLDigitalOutputPrescalers, string>>(digitalOutputPrescalers);
        }

        public static ObservableCollectionEx<KVPair<MiniDLDigitalOutputMode, string>> UIMiniDLDigitalOutputModes()
        {
            IEnumerable<KVPair<MiniDLDigitalOutputMode, string>> digitalOutputModes = DBEnum<MiniDLDigitalOutputMode>.GetConstants()
                                                .Select(x => new KVPair<MiniDLDigitalOutputMode, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLDigitalOutputMode, string>>(digitalOutputModes);
        }

        public static ObservableCollectionEx<KVPair<MiniDLDigitalOutputVolumeIdentifier, string>> UIMiniDLDigitalOutputVolumeIdentifiers()
        {
            IEnumerable<KVPair<MiniDLDigitalOutputVolumeIdentifier, string>> digitalOutputVolumeIdentifiers = DBEnum<MiniDLDigitalOutputVolumeIdentifier>.GetConstants()
                                                .Select(x => new KVPair<MiniDLDigitalOutputVolumeIdentifier, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLDigitalOutputVolumeIdentifier, string>>(digitalOutputVolumeIdentifiers);
        }

        public static ObservableCollectionEx<KVPair<MiniDLDigitalOutputCommandState, string>> UIMiniDLDigitalOutputCommandStates()
        {
            IEnumerable<KVPair<MiniDLDigitalOutputCommandState, string>> digitalOutputCommandStates = DBEnum<MiniDLDigitalOutputCommandState>.GetConstants()
                                                .Select(x => new KVPair<MiniDLDigitalOutputCommandState, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLDigitalOutputCommandState, string>>(digitalOutputCommandStates);
        }

        public static ObservableCollectionEx<KVPair<MiniDLCompressibilityFormula, string>> UIMiniDLMiniDLCompressibilityFormulas()
        {
            IEnumerable<KVPair<MiniDLCompressibilityFormula, string>> items = DBEnum<MiniDLCompressibilityFormula>.GetConstants()
                                                .Select(x => new KVPair<MiniDLCompressibilityFormula, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLCompressibilityFormula, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<MiniDLSensors, string>> UIMiniDLSensors()
        {
            IEnumerable<KVPair<MiniDLSensors, string>> items = DBEnum<MiniDLSensors>.GetConstants()
                                                .Select(x => new KVPair<MiniDLSensors, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<MiniDLSensors, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<UnitMeasures, string>> UIMiniDLUnitMeasuresForPressure()
        {
            const string PressureDBTag = "Pressure";
            return UIMiniDLUnitMeasuresForDBTag(PressureDBTag);
        }

        public static ObservableCollectionEx<KVPair<UnitMeasures, string>> UIMiniDLUnitMeasuresForDBTag(string dbTag)
        {
            IEnumerable<KVPair<UnitMeasures, string>> unitMeasures = DBEnum<UnitMeasures>.GetConstantsWithDBDescription(dbTag)
                .Select(x => new KVPair<UnitMeasures, string>(x.Key, ContractsResources.GetLocalizedDBDescription(x.Key, dbTag)));
            return new ObservableCollectionEx<KVPair<UnitMeasures, string>>(unitMeasures);
        }

        public static ObservableCollectionEx<KVPair<EnigmaDeviceWorkingModeValues, string>> UIDeviceWorkingModeValues()
        {
            IEnumerable<KVPair<EnigmaDeviceWorkingModeValues, string>> items = DBEnum<EnigmaDeviceWorkingModeValues>.GetConstants()
                                                 .Select(x => new KVPair<EnigmaDeviceWorkingModeValues, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<EnigmaDeviceWorkingModeValues, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<EnigmaPowerSupplyModeValues, string>> UIPowerSupplyModeValues()
        {
            IEnumerable<KVPair<EnigmaPowerSupplyModeValues, string>> items = DBEnum<EnigmaPowerSupplyModeValues>.GetConstants()
                                                 .Select(x => new KVPair<EnigmaPowerSupplyModeValues, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<EnigmaPowerSupplyModeValues, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<EnigmaRefreshIntervals, string>> UIEnigmaRefreshIntervals()
        {
            IEnumerable<KVPair<EnigmaRefreshIntervals, string>> items = DBEnum<EnigmaRefreshIntervals>.GetConstants()
                                                 .Select(x => new KVPair<EnigmaRefreshIntervals, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<EnigmaRefreshIntervals, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<EnigmaPostCardReasonValues, string>> UIPostCardReasonValues()
        {
            IEnumerable<KVPair<EnigmaPostCardReasonValues, string>> items = DBEnum<EnigmaPostCardReasonValues>.GetConstants()
                                               .Select(x => new KVPair<EnigmaPostCardReasonValues, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<EnigmaPostCardReasonValues, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<DLMSPM1OrphanNetworkStatusMode, string>> UIOrphanNetworkStatusModes()
        {
            IEnumerable<KVPair<DLMSPM1OrphanNetworkStatusMode, string>> items = DBEnum<DLMSPM1OrphanNetworkStatusMode>.GetConstants()
                                                  .Select(x => new KVPair<DLMSPM1OrphanNetworkStatusMode, string>(x, ContractsResources.GetLocalizedDBDescription(x)));

            return new ObservableCollectionEx<KVPair<DLMSPM1OrphanNetworkStatusMode, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<Calibro, string>> UICalibrosSupportedByModel(IDeviceModel model)
        {
            List<Calibro> supportedList = model.Calibri();

            IEnumerable<KVPair<Calibro, string>> items = DBEnum<Calibro>.GetConstants()
                                                .Where(x => supportedList.Contains(x) || x == Calibro.Undefined)
                                                .Select(x => new KVPair<Calibro, string>(x, ContractsResources.GetLocalizedDBDescription(x)));
            return new ObservableCollectionEx<KVPair<Calibro, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<TraceLoadProfilePeriod, uint>> UITraceLoadProfilePeriods()
        {
            IEnumerable<KVPair<TraceLoadProfilePeriod, uint>> items = DBEnum<TraceLoadProfilePeriod>.GetConstants()
                                                  .Select(x => new KVPair<TraceLoadProfilePeriod, uint>(x, (uint)x));

            return new ObservableCollectionEx<KVPair<TraceLoadProfilePeriod, uint>>(items);
        }

        public static ObservableCollectionEx<KVPair<uint?, string>> UIPushSchedulerSettingsYears()
        {
            List<KVPair<uint?, string>> items = new List<KVPair<uint?, string>>();
            items.Add(new KVPair<uint?, string>(null, null));
            items.Add(new KVPair<uint?, string>(0, ResourcesHelper.GetResourceString("AllYears")));
            int todayYear = DateTime.Today.Year;
            items.Add(new KVPair<uint?, string>((uint)DateTime.Today.Year, todayYear.ToString()));
            items.Add(new KVPair<uint?, string>((uint)DateTime.Today.Year + 1, (todayYear + 1).ToString()));

            return new ObservableCollectionEx<KVPair<uint?, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<uint?, string>> UIPushSchedulerSettingsMonthNames()
        {
            List<KVPair<uint?, string>> items = new List<KVPair<uint?, string>>();
            items.Add(new KVPair<uint?, string>(null, null));
            items.Add(new KVPair<uint?, string>(0, ResourcesHelper.GetResourceString("AllMonths")));
            items.Add(new KVPair<uint?, string>(13, ResourcesHelper.GetResourceString("GeneralMonthSummerTimeStart")));
            items.Add(new KVPair<uint?, string>(14, ResourcesHelper.GetResourceString("GeneralMonthEndOfSummerTime")));
            items.Add(new KVPair<uint?, string>(1, ResourcesHelper.GetResourceString("GeneralMonthNameJanuary")));
            items.Add(new KVPair<uint?, string>(2, ResourcesHelper.GetResourceString("GeneralMonthNameFebruary")));
            items.Add(new KVPair<uint?, string>(3, ResourcesHelper.GetResourceString("GeneralMonthNameMarch")));
            items.Add(new KVPair<uint?, string>(4, ResourcesHelper.GetResourceString("GeneralMonthNameApril")));
            items.Add(new KVPair<uint?, string>(5, ResourcesHelper.GetResourceString("GeneralMonthNameMay")));
            items.Add(new KVPair<uint?, string>(6, ResourcesHelper.GetResourceString("GeneralMonthNameJune")));
            items.Add(new KVPair<uint?, string>(7, ResourcesHelper.GetResourceString("GeneralMonthNameJuly")));
            items.Add(new KVPair<uint?, string>(8, ResourcesHelper.GetResourceString("GeneralMonthNameAugust")));
            items.Add(new KVPair<uint?, string>(9, ResourcesHelper.GetResourceString("GeneralMonthNameSeptember")));
            items.Add(new KVPair<uint?, string>(10, ResourcesHelper.GetResourceString("GeneralMonthNameOctober")));
            items.Add(new KVPair<uint?, string>(11, ResourcesHelper.GetResourceString("GeneralMonthNameNovember")));
            items.Add(new KVPair<uint?, string>(12, ResourcesHelper.GetResourceString("GeneralMonthNameDecember")));

            return new ObservableCollectionEx<KVPair<uint?, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<uint?, string>> UIPushSchedulerSettingsDaysInMonth()
        {
            List<KVPair<uint?, string>> items = new List<KVPair<uint?, string>>();
            items.Add(new KVPair<uint?, string>(null, null));
            items.Add(new KVPair<uint?, string>(0, ResourcesHelper.GetResourceString("AllDays")));
            items.Add(new KVPair<uint?, string>(32, ResourcesHelper.GetResourceString("PenultimateDayOfMonth")));
            items.Add(new KVPair<uint?, string>(33, ResourcesHelper.GetResourceString("LastDayOfMonth")));

            Enumerable.Range(1, 31).Each(x => items.Add(new KVPair<uint?, string>((uint)x, x.ToString())));

            return new ObservableCollectionEx<KVPair<uint?, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<uint?, string>> UIPushSchedulerSettingsDayOfWeekNames()
        {
            List<KVPair<uint?, string>> items = new List<KVPair<uint?, string>>();
            items.Add(new KVPair<uint?, string>(null, null));
            items.Add(new KVPair<uint?, string>(0, ResourcesHelper.GetResourceString("AllDays")));
            items.Add(new KVPair<uint?, string>(8, ResourcesHelper.GetResourceString("EverydayOfTheMonthFromBeginningOfTheMonth")));
            items.Add(new KVPair<uint?, string>(9, ResourcesHelper.GetResourceString("EverydayOfTheMonthFromSecondDayOfTheMonth")));

            items.Add(new KVPair<uint?, string>(10, ResourcesHelper.GetResourceString("EverydayOfTheMonthFromThirdDayOfTheMonth")));
            items.Add(new KVPair<uint?, string>(11, ResourcesHelper.GetResourceString("EndOfBillingPeriod")));
            items.Add(new KVPair<uint?, string>(12, ResourcesHelper.GetResourceString("IntervalPeriod")));

            items.Add(new KVPair<uint?, string>(1, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameMonday")));
            items.Add(new KVPair<uint?, string>(2, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameTuesday")));
            items.Add(new KVPair<uint?, string>(3, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameWednesday")));
            items.Add(new KVPair<uint?, string>(4, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameThursday")));
            items.Add(new KVPair<uint?, string>(5, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameFriday")));
            items.Add(new KVPair<uint?, string>(6, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameSaturday")));
            items.Add(new KVPair<uint?, string>(7, ResourcesHelper.GetResourceString("GeneralDayOfWeekNameSunday")));

            return new ObservableCollectionEx<KVPair<uint?, string>>(items);
        }

        public static ObservableCollectionEx<KVPair<byte?, string>> UIManualCommunicationPushIndexes()
        {
            List<KVPair<byte?, string>> items = new List<KVPair<byte?, string>>();
            items.Add(new KVPair<byte?, string>(null, null));
            items.Add(new KVPair<byte?, string>(1, ResourcesHelper.GetResourceString("ManualCommunicationPushPush1")));
            items.Add(new KVPair<byte?, string>(2, ResourcesHelper.GetResourceString("ManualCommunicationPushPush2")));
            items.Add(new KVPair<byte?, string>(3, ResourcesHelper.GetResourceString("ManualCommunicationPushPush3")));
            items.Add(new KVPair<byte?, string>(4, ResourcesHelper.GetResourceString("ManualCommunicationPushPush4")));

            return new ObservableCollectionEx<KVPair<byte?, string>>(items);
        }
    }
}