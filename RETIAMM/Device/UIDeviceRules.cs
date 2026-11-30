using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.Device
{
    public static class UIDeviceRules
    {
        public static bool IsPendingActivityCountdownSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PENDING_ACTIVITY_COUNTDOWN);
        }

        public static bool IsPendingActivityCountdownEndingCapabilitySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PENDING_ACTIVITY_COUNTDOWN_ENDING_CAPABILITY);
        }

        public static bool IsWarningStatusNCMNDependentSequenceSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_STATUS_NC_MN_DEPENDENT_SEQUENCE);
        }

        public static bool IsWarningStatusNOMNDependentSequenceSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WARNING_STATUS_NO_MN_DEPENDENT_SEQUENCE);
        }

        public static bool IsHostAddressSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_IP)
                    && model.Supports(UIModelParam.SAC_PORT)
                    && !model.Supports(UIModelParam.CLIENT1)
                    && !model.Supports(UIModelParam.CLIENT2);
        }

        public static bool IsClient1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CLIENT1)
                && IsClientSupported(model);
        }

        public static bool IsClient2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CLIENT2)
                && IsClientSupported(model);
        }

        private static bool IsClientSupported(IDeviceModel model)
        {
            return IsClientGPRSSupported(model) || IsClientGSMSupported(model);
        }

        private static bool IsClientGPRSSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_IP) && model.Supports(UIModelParam.SAC_PORT);
        }

        private static bool IsClientGSMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TEL);
        }

        public static bool IsMiniDLSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MINIDL);
        }

        public static bool IsSimICCIDSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIM_ICCID) || IsMiniDLSupported(model);
        }

        public static bool IsSimOnChipSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIM_ON_CHIP);
        }

        public static bool IsSimTelephoneSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIM_TEL)
                || UIDeviceRules.IsMiniDLSupported(model)
                || UIDeviceRules.IsDroneKompactSupported(model);
        }

        public static bool IsBattery0RemainingUseTimeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0);
        }

        public static bool IsBattery0RemainingUsePercentageSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0_AS_PERCENTAGE);
        }

        public static bool IsBattery1RemainingUseTimeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1);
        }

        public static bool IsBattery1RemainingUsePercentageSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1_AS_PERCENTAGE);
        }

        public static bool IsBatteryChangeCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_CTR);
        }

        public static bool IsBatteryChangeDLMSUniTSSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_DLMS_UNITS);
        }

        public static bool IsBatteryChangeFiorentiniExplorerMiniSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_MINI);
        }

        public static bool IsBatteryChangeFiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsBatteryChangeFiorentiniHMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_HM);
        }

        public static bool IsBatteryChangeSiconiaNBIoTSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_SICONIA_NBIOT);
        }

        public static bool IsBatteryChangeItronGallusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_GALLUS);
        }

        public static bool IsBatteryChangeSamgasSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_SAMGAS_DLMS_UNITS);
        }

        public static bool IsBatteryChangeTecnosystemPitagoraSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_TECNOSYSTEM_PITAGORA);
        }

        public static bool IsBatteryChangeItronCorusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_CORUS);
        }

        public static bool IsBattery0Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_0);
        }

        public static bool IsBattery1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_1);
        }

        public static bool IsBatteryM1CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M1_CTR);
        }

        public static bool IsBatteryM2CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M2_CTR);
        }

        public static bool IsBatteryM3CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M3_CTR);
        }

        public static bool IsBatteryM4CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_M4_CTR);
        }

        public static bool IsBatteryChangeRF1sVGDLMSSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_RF1_sVG_DLMS);
        }

        public static bool IsVBSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VB);
        }

        public static bool IsVESupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VE);
        }

        public static bool IsVMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VM);
        }

        public static bool IsVMESupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VME);
        }

        public static bool IsVMSetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VM_S);
        }

        public static bool IsVBSetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VB_S);
        }

        public static bool IsStartOfConventionalGasDaySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GAS_HOD);
        }

        public static bool IsClockSupported(IDeviceModel model, bool forWritingAlso)
        {
            if (!forWritingAlso)
            {
                return model.Supports(UIModelParam.CLOCK) || model.Supports(UIModelParam.ENIGMA_DRONE_KOMPACT);
            }
            else
            {
                return model.Supports(UIModelParam.CLOCK);
            }
        }

        public static bool IsDaylightSavingsEnabledReadSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.AUTO_DLS);
        }

        public static bool IsTimeZoneSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TZONE);
        }

        public static bool IsTimeZoneForDaylightSavingsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TZONE_FOR_DLS);
        }

        public static bool IsAtLeastTimeZoneFeaturesSupported(IDeviceModel model)
        {
            return IsTimeZoneSupported(model) || IsTimeZoneForDaylightSavingsSupported(model);
        }

        public static bool IsApnPasswordSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.APN_PWD);
        }

        public static bool IsApnUserNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.APN_USN);
        }

        public static bool IsPLMNSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PLMN);
        }

        public static bool IsApnSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.APN);
        }

        public static bool IsGSMSignalLastCommunicationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GSM_SIGNAL_DBM_LAST_COM);
        }

        public static bool IsGSMSignalInstantSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.GSM_SIGNAL_DB_INSTANT);
        }

        public static bool IsPM1ChannelSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL);
        }

        public static bool IsPhysicalChannelInformationPlanSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_2_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_3_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_4_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan5Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_5_DLMS_UNITS);
        }

        public static bool IsPhysicalChannelInformationPlan6Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_CHANNEL_PLAN_6_DLMS_UNITS);
        }

        public static bool IsPushFrequency1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_FREQUENCY1);
        }
        public static bool IsPushFrequency2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_FREQUENCY2);
        }

        public static bool IsPinSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PIN);
        }

        public static bool IsPM1PushSupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.PushData, model, App.UserContext.IDN);
            return isSupported && model.Supports(UIModelParam.PM1_PUSH);
        }

        public static bool IsPM1AffiliationSupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.PM1Affiliation, model, App.UserContext.IDN);
            return isSupported && model.Supports(UIModelParam.PM1_AFFILIATION);
        }

        public static bool IsPM1OrfanoSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_ORFANO);
        }

        public static bool IsPM1TransmittingERPower2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_2);
        }

        public static bool IsPM1TransmittingERPower3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_3);
        }

        public static bool IsPM1TransmittingERPower4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_4);
        }

        public static bool IsPM1TransmittingERPower5Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_5);
        }

        public static bool IsPM1TransmittingERPower6Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER_6);
        }

        public static bool IsPM1TransmittingERPowerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_TX_POWER);
        }

        public static bool IsEnableSACCommunicationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_SAC_COMMUNICATION);
        }

        public static bool IsEnableAutoConnectSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENABLE_AUTO_CONNECT);
        }

        public static bool IsCommunicationTestSupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.CommunicationTest, model, App.UserContext.IDN);
            return isSupported && model.Supports(UIModelParam.SAC_COMM_TEST);
        }

        public static bool IsCurrentDiagnosticCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTIC_CTR);
        }

        public static bool IsCurrentDiagnosticUnitsGatewaySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTIC_UNITS_GATEWAY);
        }

        public static bool IsCurrentDiagnosticUnitsMeterSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTIC_UNITS_METER);
        }

        public static bool IsFirmwareUpdateUniTSManagementSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_UNITS_MG);
        }

        public static bool IsFirmwareUpdateUniTSInstallerMaintainerSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_UNITS_IM);
        }

        public static bool IsFirmwareHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_H);
        }

        public static bool IsFirmwareHImageFileNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_H_UPDATE_FILENAME);
        }

        public static bool IsFirmwareImageFileNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_FILENAME);
        }

        public static bool IsFirmwareLSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_L);
        }

        public static bool IsFirmwareLImageFileNameSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_L_UPDATE_FILENAME);
        }

        public static bool IsFirmwareUpdateHashTagSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_HASHTAG);
        }

        public static bool IsFirmwareUpdateKDLSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_KDL);
        }

        public static bool IsKeyCSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.KEYC);
        }

        public static bool IsFirmwareUpdateTransferModeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_TRANSFER_MODE);
        }

        public static bool IsFWUpdateVersionDescriptionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION);
        }

        public static bool IsFWUpdateVersionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_UPDATE_VERSION);
        }

        public static bool IsFWSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW);
        }

        public static bool IsMetrologicalFirmwareVersionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_M);
        }

        public static bool IsNonMetrologicalFirmwareVersionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FW_NM);
        }

        public static bool IsPM1InstallationModeSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_INSTALLATION_MODE);
        }

        public static bool IsDiscoCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCO_CTR);
        }

        public static bool IsDiscoDLMSSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCO_DLMS);
        }

        public static bool IsDiscoEnigmaSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCO_ENIGMA);
        }

        public static bool IsAtLeastDiscoSupported(IDeviceModel model)
        {
            return IsDiscoDLMSSupported(model) || IsDiscoCTRSupported(model);
        }

        public static bool IsPDRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PDR);
        }

        public static bool IsSerialNumberSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SN);
        }

        public static bool IsAssociatedMeterSerialNumberSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SN_CONT);
        }

        public static bool IsRadioModuleSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.RADIO_MODULE);
        }

        public static bool IsBlackListSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BLACK_LIST);
        }

        public static bool IsBlackListEntriesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BLACK_LIST_ENTRIES);
        }

        public static bool IsBlackListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BLACK_LIST_RESET);
        }

        public static bool IsDailyLoadProfileSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_LOAD_PROFILE);
        }

        public static bool IsEnrolledDetectedListSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENROLLED_DETECTED_LIST);
        }

        public static bool IsEnrolledDetectedListEntriesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENROLLED_DETECTED_LIST_ENTRIES);
        }

        public static bool IsEnrolledDetectedListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENROLLED_DETECTED_LIST_RESET);
        }

        public static bool IsEventLogBookSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EVENT_LOGBOOK);
        }

        private static bool IsEventLogBookDLMSFeatureSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EVENT_LOGBOOK_DLMS_UNITS);
        }

        public static bool IsEventLogBookDLMSSupported(IDeviceModel model)
        {
            return IsEventLogBookSupported(model)
                && IsEventLogBookDLMSFeatureSupported(model);
        }

        public static bool IsEventLogBookItronCorusSupported(IDeviceModel model)
        {
            return IsEventLogBookSupported(model)
               && IsEventLogBookItronCorusFeatureSupported(model);
        }

        private static bool IsEventLogBookItronCorusFeatureSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EVENT_LOGBOOK_ITRON_CORUS);
        }

        public static bool IsEventLogBookEntriesInUseSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EVENT_LOGBOOK_ENTRIES);
        }

        public static bool IsEventLogBookResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.EVENT_LOGBOOK_RESET);
        }

        public static bool IsMetrologicalLogBookSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_LOGBOOK);
        }

        private static bool IsMetrologicalLogBookCTRFeatureSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_CTR);
        }

        public static bool IsMetrologicalLogBookCTRSupported(IDeviceModel model)
        {
            return IsMetrologicalLogBookSupported(model)
                && IsMetrologicalLogBookCTRFeatureSupported(model);
        }

        private static bool IsMetrologicalLogBookDLMSUniTSFeatureSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_DLMS_UNITS);
        }

        public static bool IsMetrologicalLogBookDLMSUniTSSupported(IDeviceModel model)
        {
            return IsMetrologicalLogBookSupported(model)
               && IsMetrologicalLogBookDLMSUniTSFeatureSupported(model);
        }

        public static bool IsMetrologicalLogBookItronCorusFeatureSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_ITRON_CORUS);
        }

        public static bool IsMetrologicalLogBookItronCorusSupported(IDeviceModel model)
        {
            return IsMetrologicalLogBookSupported(model)
              && IsMetrologicalLogBookItronCorusFeatureSupported(model);
        }

        public static bool IsMetrologicalLogBookEntriesInUseSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE);
        }

        public static bool IsMetrologicalLogBookResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.METROLOGICAL_LOGBOOK_RESET);
        }

        public static bool IsNotEnrolledDetectedListSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NOT_ENROLLED_DETECTED_LIST);
        }

        public static bool IsNotEnrolledListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NOT_ENROLLED_DETECTED_LIST_RESET);
        }

        public static bool IsNotEnrolledDetectedListEntriesInUseSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NOT_ENROLLED_DETECTED_LIST_ENTRIES);
        }

        public static bool IsTracePHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_P_H);
        }

        public static bool IsTraceQBHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_QB_H);
        }

        public static bool IsTraceQMHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_QM_H);
        }

        public static bool IsTraceTHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_T_H);
        }

        public static bool IsWhiteListSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WHITE_LIST);
        }

        public static bool IsWhiteListEntriesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WHITE_LIST_ENTRIES);
        }

        public static bool IsWhiteListResetSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WHITE_LIST_RESET);
        }

        public static bool IsSigilloHWEcorSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_ECOR);
        }

        public static bool IsSigilloHwSwitch11FiorentiniExplorerMiniSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH11_FIORENTINI_EXPLORER_MINI);
        }

        public static bool IsSigilloHwSwitch11FiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCH11_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsSigilloHWSwitchProgItronCorusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_SWITCHPROG_ITRON_CORUS);
        }

        public static bool IsSigilloHWTastoProgFiorentiniExplorerMiniSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_TASTO_PROG_FIORENTINI_EXPLORER_MINI);
        }

        public static bool IsSigilloHWTastoProgFiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_TASTO_PROG_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsSigilloHWTastoProgTecnosystemPitagoraSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIGILLO_HW_TASTO_PROG_TECNOSYSTEM_PITAGORA);
        }

        public static bool IsPHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.P_H);
        }

        public static bool IsPSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.P);
        }

        public static bool IsQBHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QB_H);
        }

        public static bool IsQBSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QB);
        }

        public static bool IsQMHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QM_H);
        }

        public static bool IsQMSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QM);
        }

        public static bool IsTHSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.T_H);
        }

        public static bool IsTSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.T);
        }

        public static bool IsTCelsiusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.T_CELSIUS);
        }

        public static bool IsIMSetupSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.IM_SETUP);
        }

        public static bool IsResetCurrentDiagnosticSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTIC_RESET);
        }

        public static bool IsDeviceStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.UNITS_STATUS);
        }

        public static bool IsLeakageTestDurationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_TEST_DURATION);
        }

        public static bool IsLeakageTestFlowSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LEAKAGE_TEST_FLOW);
        }

        public static bool IsValveClosureCauseSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CLOSURE_CAUSE);
        }

        public static bool IsValveConfigurationPGVSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CONFIGURATION_PGV);
        }

        public static bool IsItronValveConfigurationAdditionalSettingsSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON);
        }

        public static bool IsValveEnablePasswordSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_ENABLE_PASSWORD);
        }

        public static bool IsValveNumberOfDaysWithoutCommsThresholdSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD);
        }

        public static bool IsValveControlStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_REMOTE_CONTROL);
        }

        public static bool IsValveOutputStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VALVE_STATE);
        }

        public static bool IsCloseValveOutputStateWriteSupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.ValveStateManagement, model, App.UserContext.IDN);
            return isSupported && model.Supports(UIModelParam.VALVE_REMOTE_DISCONNECT);
        }

        public static bool IsOpenValveOutputStateWriteSupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.ValveStateManagement, model, App.UserContext.IDN);
            return isSupported && model.Supports(UIModelParam.VALVE_REMOTE_RECONNECT);
        }

        public static bool IsWakeUp1Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP1);
        }

        public static bool IsWakeUp2Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP2);
        }

        public static bool IsWakeUp3Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP3);
        }

        public static bool IsWakeUp4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP4);
        }

        public static bool IsWakeUp5Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP5);
        }

        public static bool IsWakeUpDurationSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.WAKE_UP_DURATION);
        }

        public static bool IsWakeUpRandomisationStartIntervalSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL);
        }

        public static bool IsPushSettingsOnOpenedValveSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SETTINGS_ON_OPENED_VALVE);
        }

        public static bool IsPushSettingsOnClosedValveSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SETTINGS_ON_CLOSED_VALVE);
        }

        public static bool IsPushSettingsOnOrphanStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PUSH_SETTINGS_ON_ORPHAN_STATE);
        }

        public static bool IsUnitsMonitoringCommunicationDataSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MONITORING_COMMUNICATION_DATA);
        }

        public static bool IsVmsFiorentiniExplorerPlusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.VM_S_FIORENTINI_EXPLORER_PLUS);
        }

        public static bool IsMiniEVCDSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MINIEVCD);
        }

        public static bool IsCurrentDiagnosticsModemItronGallusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CURRENT_DIAGNOSTIC_MODEM_ITRON_GALLUS);
        }

        public static bool IsNetworkCouplingStrategySupported(IDeviceModel model)
        {
            return IsNextSupported(model);
        }

        public static bool IsTelephoneOperatorRoamingCodeSupported(IDeviceModel model)
        {
            return IsNextSupported(model);
        }

        public static bool IsNextSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENIGMA_NEXT);
        }

        public static bool IsDroneKompactSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ENIGMA_DRONE_KOMPACT);
        }

        public static bool IsNextOrDroneKompactSupported(IDeviceModel model)
        {
            return IsNextSupported(model) || IsDroneKompactSupported(model);
        }

        public static bool IsEnigmaModemDiagnosticsRealTimeSupported(IDeviceModel model)
        {
            return IsDroneKompactSupported(model);
        }

        public static bool IsEnigmaRestorePreviousFirmwareVersionSupported(IDeviceModel model)
        {
            return IsDroneKompactSupported(model);
        }

        public static bool IsPostCardSMSDeviceActivitySupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.PostcardSMS, model, App.UserContext.IDN);
            return isSupported;
        }

        public static bool IsLandisCustomFeatures0EESupported(IDeviceModel model, string idn)
        {
            bool isSupported = model.Name == DeviceModelNames.LANDISGYR_169 && idn == "0EE";
            return isSupported;
        }


        public static bool IsBatteryChangeMeterItaliaEcor4Supported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.BATTERY_CHANGE_METERITALIA_ECOR4);
        }

        public static bool IsPulseWeightVmSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PULSE_WEIGHT_VM);
        }

        public static bool IsSizeContSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SIZE_CONT);
        }

        public static bool IsCO2CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CO2_CTR);
        }

        public static bool IsH2CTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.H2_CTR);
        }

        public static bool IsPCSCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PCS_CTR);
        }

        public static bool IsDGasCTRSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DGAS_CTR);
        }

        public static bool IsSupplyControlStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SUPPLY_REMOTE_CONTROL);
        }

        public static bool IsSupplyOutputStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SUPPLY_STATE);
        }

        public static bool IsCloseSupplyOutputStateWriteSupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.ValveStateManagement, model, App.UserContext.IDN);
            return isSupported && model.Supports(UIModelParam.SUPPLY_REMOTE_DISCONNECT);
        }

        public static bool IsOpenSupplyOutputStateWriteSupported(IDeviceModel model)
        {
            bool isSupported = BLWorkOrder.IsDeviceActivityCauseSupported(DeviceActivityCauses.ValveStateManagement, model, App.UserContext.IDN);
            return isSupported && model.Supports(UIModelParam.SUPPLY_REMOTE_RECONNECT);
        }

        public static bool IsPODSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.POD);
        }

        public static bool IsMeteringPointIDSupported(IDeviceModel model)
        {
            return IsPDRSupported(model) || IsPODSupported(model);
        }

        public static bool IsActiveEnergyImportTotSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ACTIVE_ENERGY_IMPORT_TOT);
        }

        public static bool IsActiveEnergyExportTotSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.ACTIVE_ENERGY_EXPORT_TOT);
        }

        public static bool IsReactiveEnergyQITotSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REACTIVE_ENERGY_QI_TOT);
        }

        public static bool IsReactiveEnergyQIITotSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REACTIVE_ENERGY_QII_TOT);
        }

        public static bool IsReactiveEnergyQIIITotSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REACTIVE_ENERGY_QIII_TOT);
        }

        public static bool IsReactiveEnergyQIVTotSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.REACTIVE_ENERGY_QIV_TOT);
        }

        public static bool IsMaxDemandActivePowerImportSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MAX_DEMAND_ACTIVE_POWER_IMPORT_TOT);
        }

        public static bool IsMaxDemandActivePowerExportSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MAX_DEMAND_ACTIVE_POWER_EXPORT_TOT);
        }

        public static bool IsInstantaneousActivePowerExportSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_ACTIVE_POWER_EXPORT);
        }

        public static bool IsInstantaneousActivePowerImportSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INSTANTANEOUS_ACTIVE_POWER_IMPORT);
        }

        public static bool IsStandardEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.STANDARD_EVENT);
        }

        public static bool IsDownloadStandardEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsStandardEventSupported(model) && model.Supports(UIModelParam.STANDARD_EVENT_DATE_RANGE);
        }

        public static bool IsPowerContractEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.POWER_CONTRACT_EVENT);
        }

        public static bool IsDownloadPowerContractEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsPowerContractEventSupported(model) && model.Supports(UIModelParam.POWER_CONTRACT_EVENT_DATE_RANGE);
        }

        public static bool IsFirmwareEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FIRMWARE_EVENT);
        }

        public static bool IsDownloadFirmwareEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsFirmwareEventSupported(model) && model.Supports(UIModelParam.FIRMWARE_EVENT_DATE_RANGE);
        }

        public static bool IsSynchronizationEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SYNCHRONIZATION_EVENT);
        }

        public static bool IsDownloadSynchronizationEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsSynchronizationEventSupported(model) && model.Supports(UIModelParam.SYNCHRONIZATION_EVENT_DATE_RANGE);
        }

        public static bool IsConfigurationEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.CONFIGURATION_EVENT);
        }

        public static bool IsDownloadConfigurationEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsConfigurationEventSupported(model) && model.Supports(UIModelParam.CONFIGURATION_EVENT_DATE_RANGE);
        }

        public static bool IsDisconnectControlEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DISCONNECT_CONTROL_EVENT);
        }

        public static bool IsDownloadDisconnectControlEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsDisconnectControlEventSupported(model) && model.Supports(UIModelParam.DISCONNECT_CONTROL_EVENT_DATE_RANGE);
        }

        public static bool IsPowerFailuresEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.POWER_FAILURES_EVENT);
        }

        public static bool IsDownloadPowerFailuresEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsPowerFailuresEventSupported(model) && model.Supports(UIModelParam.POWER_FAILURES_EVENT_DATE_RANGE);
        }

        public static bool IsQualityOfServicesEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.QUALITY_OF_SERVICES_EVENT);
        }

        public static bool IsDownloadQualityOfServicesEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsQualityOfServicesEventSupported(model) && model.Supports(UIModelParam.QUALITY_OF_SERVICES_EVENT_DATE_RANGE);
        }

        public static bool IsFraudEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.FRAUD_EVENT);
        }

        public static bool IsDownloadFraudEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsFraudEventSupported(model) && model.Supports(UIModelParam.FRAUD_EVENT_DATE_RANGE);
        }

        public static bool IsDemandManagementEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DEMAND_MANAGEMENT_EVENT);
        }

        public static bool IsDownloadDemandManagementEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsDemandManagementEventSupported(model) && model.Supports(UIModelParam.DEMAND_MANAGEMENT_EVENT_DATE_RANGE);
        }

        public static bool IsCommonEventSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.COMMON_EVENT);
        }

        public static bool IsDownloadCommonEventWithDateRangeSupported(IDeviceModel model)
        {
            return IsCommonEventSupported(model) && model.Supports(UIModelParam.COMMON_EVENT_DATE_RANGE);
        }

        public static bool IsJanzTraceLoadProfilePeriodSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.JANZ_TRACE_LOAD_PROFILE_PERIOD);
        }

        public static bool IsMonthlyEnergySamplesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MONTHLY_ENERGY_SAMPLES);
        }

        public static bool IsTraceEnergySamplesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.TRACE_ENERGY_SAMPLES);
        }

        public static bool IsDailyEnergySamplesSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DAILY_ENERGY_SAMPLES);
        }

        public static bool IsMonthlyEnergySamplesFromToSupported(IDeviceModel model)
        {
            return IsMonthlyEnergySamplesSupported(model);
        }

        public static bool IsTraceEnergySamplesFromToSupported(IDeviceModel model)
        {
            return IsTraceEnergySamplesSupported(model);
        }

        public static bool IsDailyEnergySamplesFromToSupported(IDeviceModel model)
        {
            return IsDailyEnergySamplesSupported(model);
        }

        public static bool IsModemNetworkStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MODEM_NETWORK_STATUS);
        }

        public static bool IsModemStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.MODEM_STATUS);
        }

        public static bool IsPP4ModemStatusSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.PP4_MODEM_STATUS);
        }

        public static bool IsNetworkStatusOrphanStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NETWORK_STATUS_ORPHAN_STATE);
        }

        public static bool IsNetworkStatusConnectionStateSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NETWORK_STATUS_CONNECTION_STATE);
        }

        public static bool IsNetworkStatusCommunicationSessionSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION);
        }

        public static bool IsNetworkStatusStrategySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.NETWORK_STATUS_STRATEGY);
        }

        public static bool IsRadioSignalQualitySupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.RADIO_SIGNAL_QUALITY);
        }

        public static bool IsInternalIPSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INTERNAL_IP);
        }

        public static bool IsInternalPortSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.INTERNAL_PORT);
        }

        public static bool IsJANZInternalIPPortSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.JANZ_INTERNAL_IP_PORT);
        }

        public static bool IsDeviceLoginPasswordSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.DEVICE_LOGIN_PASSWORD);
        }

        public static bool IsLteRsrqSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LTE_RSRQ);
        }

        public static bool IsLteRsrpSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LTE_RSRP);
        }

        public static bool IsLteEclSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.LTE_ECL);
        }

        public static bool IsSacCommunicationTestWithCommunicationParametersSupported(IDeviceModel model)
        {
            return model.Supports(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS);
        }
    }
}