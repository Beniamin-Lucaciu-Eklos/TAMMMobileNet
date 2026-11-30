using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media.Imaging;
using ContractsResources = RETIAMM.Resources.Contracts.Resources;
using System.Windows.Media;
using System.Windows;
using RETIAMM.MVVM.ModernUI.Converters;
using System.Threading;
using RETIAMM.MVVM.Menu;
using System.Globalization;
using RETIAMM.Common.Helpers;

namespace RETIAMM.MVVM.Helpers
{
    public static class ResourcesHelper
    {
        private const string ImagesAbsolutePath = @"pack://application:,,,/RETIAMM.Resources;component/Images/";
        private static readonly Func<string, BitmapImage> MakeImage = imagePath => new BitmapImage(new Uri(ImagesAbsolutePath + imagePath));

        public static BitmapImage ImageWindowTitle
        {
            get { return MakeImage("Logo/TAMMLogo.png"); }
        }
        public static BitmapImage ImageLogoWithBlue
        {
            get { return MakeImage("Logo/TAMMLogo_blue.png"); }
        }

        public static string AppVersion { get; private set; }
        public static string AppVersionDescription { get; set; }
        public static string AppTitle { get; set; }

        public static BitmapImage ImageApplicationTaskBar = MakeImage("RETIAMMAppIco.png");

        public static BitmapImage ImageFooterLogo = MakeImage("Logo/logo_Terranova_senza-payoff.png");
        public static BitmapImage ImageFooterLogoComplete = MakeImage("Logo/Terranova_payoff_trasparente.png");
        public static BitmapImage ImageFooterLogoOnWhiteComplete = MakeImage("Logo/Terranova_payoff_white.png");

        public static readonly BitmapImage ImageErrorRequired = MakeImage("Cat4/ErrorRequired.png");
        public static readonly BitmapImage ImageApproved = MakeImage("Cat4/approved.png");
        public static readonly BitmapImage ImageWarningUnknown = MakeImage("Cat4/WarningUnknown.png");
        public static readonly BitmapImage ImageWarningSlash = MakeImage("Cat4/WarningSlash.png");
        public static readonly BitmapImage ImageErrorDash = MakeImage("Cat4/ErrorDash.png");
        public static readonly BitmapImage ImageWarningDash = MakeImage("Cat4/WarningDash.png");
        public static readonly BitmapImage ImageError06 = MakeImage("Cat4/Error07.png");
        public static readonly BitmapImage ImageErrorMismatch = MakeImage("Cat4/ErrorMismatch.png");
        public static readonly BitmapImage ImageEmpty = MakeImage("empty.gif");
        public static readonly BitmapImage ImageFolderOpen = MakeImage("FolderOpen.png");
        public static readonly BitmapImage ImageFolderClosed = MakeImage("FolderClosed.png");
        public static readonly BitmapImage ImageHardDrive = MakeImage("HardDisk.ico");
        public static readonly BitmapImage SwitchExplorerMini = MakeImage("switch_explorer_mini.png");
        public static readonly BitmapImage SwitchExplorerPlus = MakeImage("switch_explorer_plus.png");
        public static readonly BitmapImage Display1Explorerplus = MakeImage("display_1_explorer_plus.png");
        public static readonly BitmapImage DisplayLoginExplorerPlus = MakeImage("display_login_explorer_plus.png");
        public static readonly BitmapImage ProgrammingButtonTecnosystemPitagora = MakeImage("tasto_prog_tecnosystem_pitagora.png");
        public static readonly BitmapImage HwTecnosystemPitagora = MakeImage("interno_tecnosystem_pitagora.png");

        public static readonly BitmapImage ImageHeaderWorkOrder = MakeImage("Cat1/drawable-mdpi/agenda_interventi_36x36.png");
        public static readonly BitmapImage ImageWorkOrder = ImageHeaderWorkOrder;
        public static readonly BitmapImage ImageDatePicker = ImageHeaderWorkOrder;

        public static readonly BitmapImage ImageHeaderDeviceMain = MakeImage("Cat1/drawable-xxhdpi/diagnostica_dispositivo_48x48.png");
        public static readonly BitmapImage ImageDeviceMain = MakeImage("Cat3/drawable-hdpi/Bianche/diagnostica_dispositivo_16x16.png");

        public static readonly BitmapImage ImageHeaderNewInstallation = MakeImage("Cat1/drawable-xxhdpi/nuova_installazione_48x48.png");
        public static readonly BitmapImage ImageNewInstallation = MakeImage("Cat3/drawable-hdpi/Bianche/nuova_installazione_16x16.png");

        public static readonly BitmapImage ImageHeaderNewItem = MakeImage("Cat1/drawable-xxhdpi/nuovo_intervento_48x48.png");
        public static readonly BitmapImage ImageNewItem = ImageHeaderNewItem;

        public static readonly BitmapImage ImageDeleteItem = MakeImage("deleteitem.gif");
        public static readonly BitmapImage ImageHeaderSynchronize = MakeImage("synchronize.png");
        public static readonly BitmapImage ImageSynchronize = ImageHeaderSynchronize;

        public static readonly BitmapImage ImageHeaderPushData = MakeImage("PushData.png");
        public static readonly BitmapImage ImagePushData = MakeImage("Cat3/drawable-xxhdpi/invia_dati_radio_16x16.png");
        public static readonly BitmapImage ImageSelectedPushData = MakeImage("Cat3/drawable-hdpi/Bianche/invia_dati_radio_16x16.png");

        public static readonly BitmapImage ImageHeaderMaintenance = MakeImage("Cat3/drawable-xxhdpi/manutenzione_16x16.png");
        public static readonly BitmapImage ImageMaintenance = ImageHeaderMaintenance;

        public static readonly BitmapImage ImageHeaderCommunication = MakeImage("Cat1/drawable-xxhdpi/gestione_comunicazione_48x48.png");
        public static readonly BitmapImage ImageCommunication = MakeImage("Cat3/drawable-xxhdpi/gestione_comunicazione_16x16.png");
        public static readonly BitmapImage ImageSelectedCommunication = MakeImage("Cat3/drawable-hdpi/Bianche/gestione_comunicazione_16x16.png");

        public static readonly BitmapImage ImageHeaderBatteryChange = MakeImage("Cat1/drawable-xxhdpi/sostituzione_batteria_48x48.png");
        public static readonly BitmapImage ImageBatteryChange = MakeImage("Cat3/drawable-xxhdpi/sostituzione_batteria_16x16.png");
        public static readonly BitmapImage ImageSelectedBatteryChange = MakeImage("Cat3/drawable-xxhdpi/sostituzione_batteria_16x16.png");

        public static readonly BitmapImage ImageHeaderFirmware = MakeImage("Cat1/drawable-xxhdpi/aggiornamento_firmware_48x48.png");
        public static readonly BitmapImage ImageFirmware = MakeImage("Cat3/drawable-xxhdpi/aggiornamento_firmware_16x16.png");
        public static readonly BitmapImage ImageSelectedFirmware = MakeImage("Cat3/drawable-hdpi/Bianche/aggiornamento_firmware_16x16.png");

        public static readonly BitmapImage ImageHeaderValve = MakeImage("Cat1/drawable-xxhdpi/gestione_valvola_48x48.png");
        public static readonly BitmapImage ImageValve = MakeImage("Cat3/drawable-xxhdpi/gestione_valvola_16x16.png");
        public static readonly BitmapImage ImageSelectedValve = MakeImage("Cat3/drawable-hdpi/Bianche/gestione_valvola_16x16.png");

        public static readonly BitmapImage ImageHeaderResetDiagnostics = MakeImage("Cat1/drawable-xxhdpi/reset_diagnostica_misuratore_48x48.png");
        public static readonly BitmapImage ImageResetDiagnostics = MakeImage("Cat3/drawable-xxhdpi/reset_diagnostica_16x16.png");
        public static readonly BitmapImage ImageSelectedResetDiagnostics = MakeImage("Cat3/drawable-hdpi/Bianche/reset_diagnostica_16x16.png");

        public static readonly BitmapImage ImageHeaderLeakageTest = MakeImage("Cat1/drawable-xxhdpi/test_tenuta_misuratore_48x48.png");
        public static readonly BitmapImage ImageLeakageTest = MakeImage("Cat3/drawable-xxhdpi/test_tenuta_misuratore_16x16.png");
        public static readonly BitmapImage ImageSelectedLeakageTest = MakeImage("Cat3/drawable-hdpi/Bianche/test_tenuta_misuratore_16x16.png");

        public static readonly BitmapImage ImageHeaderDataReadings = MakeImage("Cat1/drawable-xxhdpi/dati_isola.png");
        public static readonly BitmapImage ImageDataReading = MakeImage("Cat3/drawable-xxhdpi/lettura_dati_16x16.png");

        public static readonly BitmapImage ImageHeaderConfiguration = MakeImage("Cat1/drawable-xxhdpi/impostazioni_48x48.png");
        public static readonly BitmapImage ImageConfiguration = MakeImage("Cat5/drawable-xxhdpi/impostazioni_20x20.png");

        public static readonly BitmapImage ImageHeaderWorkOrderDetails = ImageHeaderMaintenance;

        public static readonly BitmapImage ImageInfo = MakeImage("Cat5/drawable-xxhdpi/i_20x20.png");
        public static readonly BitmapImage ImageMenu = MakeImage("Cat5/drawable-xxhdpi/menu_20x20.png");
        public static readonly BitmapImage ImageLogout = MakeImage("Cat2/drawable-xxhdpi/logout_16x16.png");
        public static readonly BitmapImage ImageHeaderLogin = MakeImage("Cat1/drawable-xxhdpi/login_48x48.png");
        public static readonly BitmapImage ImageComplete = MakeImage("btnComplete.gif");
        public static readonly BitmapImage ImageSave = MakeImage("Icons/Categoria2/SALVA.png");
        public static readonly BitmapImage ImageBarcode = MakeImage("Cat2/drawable-xxhdpi/barcode_32x32.png");
        public static readonly BitmapImage ImageImportWorkOrderSelected = MakeImage("Cat2/drawable-xxhdpi/importa _configurazioni_da_file_32x32.png");
        public static readonly BitmapImage ImageBack = MakeImage("arrowLeft.png");
        public static readonly BitmapImage ImageFolderExplorer = MakeImage("metroexplorerlogo.png");
        public static readonly BitmapImage ImageHeaderDeviceOperations = MakeImage("Settings.png");
        public static readonly BitmapImage ImageAccepted = MakeImage("ic_action_accept.png");
        public static readonly BitmapImage ImageDownload = MakeImage("ic_action_download.png");
        public static readonly BitmapImage ImageSearch = MakeImage("ic_action_search.png");
        public static readonly BitmapImage ImageWarning = MakeImage("ic_action_warning.png");

        public static readonly BitmapImage ImageGroupBoxHeaderDeviceInformation = MakeImage("Cat2/drawable-xxhdpi/informazioni_dispositivo_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderFirmware = MakeImage("Cat2/drawable-xxhdpi/firmware_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderDateAndTime = MakeImage("Cat2/drawable-xxhdpi/data_e_ora_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderParameterRelatedToBillings = MakeImage("Cat2/drawable-xxhdpi/parametri_fatturazioni_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderValve = MakeImage("Cat2/drawable-xxhdpi/valvola_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderBattery = MakeImage("Cat2/drawable-xxhdpi/batterie_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderRadioModules = MakeImage("Cat2/drawable-xxhdpi/moduli_radio_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderStatusAndCurrentDiagnostics = MakeImage("Cat2/drawable-xxhdpi/stato_e_diagnostica_dispositivo_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderWakeUpSettings = MakeImage("Cat2/drawable-xxhdpi/impostazioni_di_risveglio_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderSIMSettings = MakeImage("Cat2/drawable-xxhdpi/impostazioni_sim_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderGPRSSettings = MakeImage("Cat2/drawable-xxhdpi/impostazioni_gprs_32x32.png");
        public static readonly BitmapImage ImageGroupBoxHeaderSAC = MakeImage("Cat2/drawable-xxhdpi/impostazioni_sac_32x32.png");

        public static readonly BitmapImage ImageGroupBoxHeaderVolumeSettings = MakeImage("Cat2/drawable-xxhdpi/consumi.png");

        public static readonly BitmapImage ImageMisuratore = MakeImage("Cat1/drawable-xxhdpi/diagnostica_dispositivo_48x48.png");
        public static readonly BitmapImage ImageRefresh = MakeImage("Cat1/drawable-xxhdpi/refresh_48x48.png");
        public static readonly BitmapImage ImageWorld = MakeImage("Cat2/drawable-xxhdpi/ic_action_web_site.png");

        public static readonly BitmapImage ImageGroupBoxHeaderAffiliationSettings = MakeImage("Cat2/drawable-xxhdpi/impostazioni_affiliazione_con_concentratore_32x32.png");

        public static readonly BitmapImage ImageFirmwareOriginChooser = MakeImage("FileChooser.png");
        public static readonly BitmapImage ImageConnectionBatteryExplorerMini = MakeImage("collegamento_batteria_explorer_mini.png");
        public static readonly BitmapImage ImageCasingBatteryExplorerMini = MakeImage("alloggiamento_batteria_explorer_mini.png");
        public static readonly BitmapImage ImageInternDxItronCorus = MakeImage("interno_dx_itron_corus.png");
        public static readonly BitmapImage ImageMenuConfigItron = MakeImage("menu_config_itron_corus.png");
        public static readonly BitmapImage ImageMenuPowerConfigItron = MakeImage("menu_config_alimentazione1_itron_corus.png");
        public static readonly BitmapImage ImageMenuPowerConfigItron2 = MakeImage("menu_config_alimentazione2_itron_corus.png");

        public static readonly BitmapImage ImageBatteryExplorerPlus = MakeImage("batteria_explorer_plus.png");
        public static readonly BitmapImage ImageCalendar = MakeImage("Calendar.gif");

        public static readonly BitmapImage ImageActionImportant = MakeImage("icl_action_important.png");
        public static readonly BitmapImage ImageBatteryChangeMeterItaliaEcor4 = MakeImage("interno_meteritalia_ecor4.png");
        public static readonly BitmapImage ImageBatterySwitchMeterItaliaEcor4 = MakeImage("switch_meteritalia_ecor4.png");


        public static readonly ForegroundColorFromBackgroundConverter ConverterForegroundColorFromBackground = new ForegroundColorFromBackgroundConverter();
        public static readonly BoolConverter ConverterBool = new BoolConverter();
        public static readonly BoolInverterConverter ConverterBoolInverter = new BoolInverterConverter();
        public static readonly BoolNullableConverter ConverterBoolNullable = new BoolNullableConverter();
        public static readonly VisibilityConverter ConverterVisibility = new VisibilityConverter();
        public static readonly InvertedVisibilityConverter ConverterInvertedVisibility = new InvertedVisibilityConverter();
        public static readonly DateTimeToLongFormatConverter ConverterDateTimeToLongFormat = new DateTimeToLongFormatConverter();
        public static readonly DateTimeToCustomFormatConverter ConverterDateTimeToCustomFormat = new DateTimeToCustomFormatConverter();

        public static Thickness GroupBoxDefaultMargin { get; private set; }
        public static SolidColorBrush DeviceWarningBrush { get; private set; }
        public static SolidColorBrush DeviceErrorBrush { get; private set; }
        public static SolidColorBrush ReadOnlyBrush { get; private set; }
        public static SolidColorBrush AndroidGreenBrush { get; private set; }
        public static SolidColorBrush BlueAccentLightBrush { get; private set; }
        public static SolidColorBrush BlueNormalBrush { get; private set; }

        public static string UIMessage_ThisFiedIsRequired { get; private set; }
        public static string DeviceStatus_NotConfigured { get; private set; }
        public static string DeviceStatus_Maintenance { get; private set; }
        public static string DeviceStatus_InError { get; private set; }
        public static string ErrorPresent { get; private set; }
        public static string WARNINGTheValueEnteredIsDifferentFromThatSeenInTheDevice { get; private set; }
        public static string WARNINGTheValueEnteredIsNotRead { get; private set; }
        public static string MessageSelectionMandatory { get; private set; }
        public static string UIMessage_ThisFiedIsRequiredForCompletion { get; private set; }

        public static string UIMessage_WarningSACCommunicationDisabled { get; private set; }
        public static string StartCommunication { get; private set; }
        public static string NewWorkOrder { get; private set; }
        public static string MenuDeleteIntervento { get; private set; }
        public static string Company_Homepage { get { return "http://www.terranovasoftware.eu"; } }
        public static string UIMessage_WarningGatewayCommunicationDisabled { get; private set; }
        public static string WARNINGUnsynchronizedClock { get; private set; }

        public static GlyphText HomeGlypText { get; private set; }
        public static GlyphText DeviceMainGlypText { get; private set; }

        public static GlyphText NewInstallationGlypText { get; private set; }
        public static GlyphText ConfigureValveGlypText { get; private set; }

        public static GlyphText ResetCurrentDiagnosticsGlypText { get; private set; }

        public static GlyphText CommunicationManagementGlypText { get; private set; }
        public static GlyphText PM1PushDataGlypText { get; private set; }

        public static GlyphText BatteryChangeGlypText { get; private set; }
        public static GlyphText FirmwareUpdateGlypText { get; private set; }
        public static GlyphText AboutGlypText { get; private set; }
        public static GlyphText SettingsGlypText { get; private set; }
        public static GlyphText DataReadingsGlyphText { get; internal set; }
        public static GlyphText CloneConfigurationGlyphText { get; internal set; }
        public static GlyphText AdvancedSettingsGlyphText { get; internal set; }
        public static GlyphText VolumeSettingsGlyphText { get; internal set; }
        public static GlyphText WorkOrderDetailsGlyphText { get; internal set; }
        public static GlyphText RealTimeGlyphText { get; internal set; }
        public static GlyphText ReadingsArchiveGlyphText { get; internal set; }

        public const string DeviceMainUnicodeString = "\ue935";
        public const string NewInstallationUnicodeString = "\ue936";
        public const string ConfigureValveUnicodeString = "\ue934";
        public const string LeakageTestUnicodeString = "\ue931";
        public const string ResetCurrentDiagnosticsUnicodeString = "\ue930";
        public const string CommunicationManagementUnicodeString = "\ue92e";
        public const string PM1PushDataUnicodeString = "\ue92c";
        public const string CommunicationTestUnicodeString = "\ue900";
        public const string PM1AffiliationUnicodeString = "\ue900";
        public const string BatteryChangeUnicodeString = "\ue923";
        public const string FirmwareUpdateUnicodeString = "\ue92a";
        public const string DataReadingsUnicodeString = "\ue92b";
        public const string CloneConfigurationUnicodeString = "\ue927";
        public const string AdvancedSettingsUnicodeString = "\ue920";
        public const string VolumeSettingsUnicodeString = "\ue926";
        public const string WorkOrderDetailsUnicodeString = "\ue91c";
        public const string WakeUpSettingsUnicodeString = "\ue904";
        public const string ClockSettingsUnicodeString = "\ue912";
        public const string SmsUnicodeString = "\ue910";
        public const string PowerUnicodeString = "\ue911";
        public const string PreProtettiUnicodeString = "\ue91d";
        public const string ProceedUnicodeString = "\ue91f";
        public const string BatteryResetUnicodeString = "\ue922";
        public const string BatteryInfoUnicodeString = "\ue924";
        public const string CrossCallUnicodeString = "\ue928";
        public const string RefreshUnicodeString = "\ue92f";
        public const string OpenValveUnicodeString = "\ue932";
        public const string CloseValveUnicodeString = "\ue933";

        public const string AboutUnicodeString = "\ue915";
        public const string SettingsUnicodeString = "\ue938";
        public const string HomeUnicodeString = "\ue937";
        public const string CloseUnicodeString = "\ue901";
        public const string HelpUnicodeString = "\ue902";
        public const string ArchiveUnicodeString = "\ue903";
        public const string GeoPointUnicodeString = "\ue905";
        public const string FavoriteUnicodeString = "\ue906";
        public const string LogInUnicodeString = "\ue907";
        public const string logOutUnicodeString = "\ue908";
        public const string CollapseUnicodeString = "\ue909";
        public const string ExpandeUnicodeString = "\ue90a";
        public const string PreviousUnicodeString = "\ue90b";
        public const string NextUnicodeString = "\ue90c";
        public const string EditUnicodeString = "\ue90d";
        public const string DeleteUnicodeString = "\ue90e";
        public const string TrendUnicodeString = "\ue90f";
        public const string ClockUnicodeString = "\ue913";
        public const string InternetUnicodeString = "\ue914";
        public const string SearchUnicodeString = "\ue916";
        public const string AddUnicodeString = "\ue917";
        public const string FileUnicodeString = "\ue918";
        public const string CompleteWorkOrderUnicodeString = "\ue919";
        public const string ImportUnicodeString = "\ue91a";
        public const string ExportUnicodeString = "\ue91b";
        public const string FolderUnicodeString = "\ue91e";
        public const string SaveUnicodeString = "\ue921";
        public const string UndoUnicodeString = "\ue929";
        public const string UploadUnicodeString = "\ue92d";
        public const string ConfirmUnicodeString = "\ue919";
        public const string RealTimeUnicodeString = "\ue912";
        public const string PostCardSMSUnicodeString = "\ue910";
        public const string CalendarUnicodeString = "\uf073";

        //Mantenere per test icone!!!

        /*
                public const string DeviceMainUnicodeString = "\ue902";
                public const string NewInstallationUnicodeString = "\ue926";
                public const string ConfigureValveUnicodeString = "\ue929";
                public const string LeakageTestUnicodeString = "\ue934";
                public const string ResetCurrentDiagnosticsUnicodeString = "\ue903";
                public const string CommunicationManagementUnicodeString = "\ue915";
                public const string PM1PushDataUnicodeString = "\ue922";
                public const string BatteryChangeUnicodeString = "\ue924";
                public const string FirmwareUpdateUnicodeString = "\ue935";
                public const string DataReadingsUnicodeString = "\ue910";
                public const string CloneConfigurationUnicodeString = "\ue911";
                public const string AdvancedSettingsUnicodeString = "\ue912";
                public const string VolumeSettingsUnicodeString = "\ue914";
                public const string WorkOrderDetailsUnicodeString = "\ue91c";


                public const string DeviceMainUnicodeString = "\ue915";
                public const string NewInstallationUnicodeString = "\ue918";
                public const string ConfigureValveUnicodeString = "\ue919";
                public const string LeakageTestUnicodeString = "\ue91a";
                public const string ResetCurrentDiagnosticsUnicodeString = "\ue91b";
                public const string CommunicationManagementUnicodeString = "\ue91c";
                public const string PM1PushDataUnicodeString = "\ue91d";
                public const string BatteryChangeUnicodeString = "\ue922";
                public const string FirmwareUpdateUnicodeString = "\ue924";
                public const string AboutUnicodeString = "\ue915";
                public const string SettingsUnicodeString = "\ue91c";
                public const string DataReadingsUnicodeString = "\ue927";
                public const string CloneConfigurationUnicodeString = "\ue928";
                public const string AdvancedSettingsUnicodeString = "\ue928";
                public const string VolumeSettingsUnicodeString = "\ue932";
                public const string WorkOrderDetailsUnicodeString = "\ue92c";*/

        public static void BuildCache(bool forInternalTest)
        {
            AppVersion = AssemblyHelper.GetCurrentVersionWithoutRevision();

            if (forInternalTest)
            {
                AppVersionDescription = string.Format(CultureInfo.InvariantCulture, "{0} {1} - INTERNAL TEST", ResourcesHelper.FindResourceString("Version"), AppVersion);
                AppTitle = FindResourceString("AppTitle") + " " + AppVersionDescription;
            }
            else
            {
                AppVersionDescription = string.Format(CultureInfo.InvariantCulture, "{0} {1}", FindResourceString("Version"), AppVersion);
                AppTitle = FindResourceString("AppTitle");
            }

            UIMessage_ThisFiedIsRequired = FindResourceString("UIMessage_ThisFiedIsRequired");
            DeviceStatus_NotConfigured = ContractsResources.DeviceStatus_NotConfigured;
            DeviceStatus_Maintenance = ContractsResources.DeviceStatus_Maintenance;
            DeviceStatus_InError = ContractsResources.DeviceStatus_InError;
            ErrorPresent = FindResourceString("ErrorPresent");
            WARNINGTheValueEnteredIsDifferentFromThatSeenInTheDevice = FindResourceString("WARNINGTheValueEnteredIsDifferentFromThatSeenInTheDevice");
            WARNINGTheValueEnteredIsNotRead = FindResourceString("WARNINGTheValueEnteredIsNotRead");
            DeviceWarningBrush = FindResourceAs<SolidColorBrush>("DeviceWarningBrush");
            DeviceErrorBrush = FindResourceAs<SolidColorBrush>("DeviceErrorBrush");
            ReadOnlyBrush = FindResourceAs<SolidColorBrush>("ReadOnlyColorBrush");
            AndroidGreenBrush = FindResourceAs<SolidColorBrush>("AndroidGreenBrush");
            MessageSelectionMandatory = FindResourceString("MessageSelectionMandatory");
            UIMessage_ThisFiedIsRequiredForCompletion = FindResourceString("UIMessage_ThisFiedIsRequiredForCompletion");
            UIMessage_WarningSACCommunicationDisabled = FindResourceString("UIMessage_WarningSACCommunicationDisabled");
            StartCommunication = FindResourceString("StartCommunication");
            NewWorkOrder = FindResourceString("NewWorkOrder");
            MenuDeleteIntervento = FindResourceString("MenuDeleteIntervento");
            GroupBoxDefaultMargin = (Thickness)FindResource("GroupBoxDefaultMargin");
            UIMessage_WarningGatewayCommunicationDisabled = FindResourceString("UIMessage_WarningGatewayCommunicationDisabled");
            HomeGlypText = new GlyphText(null, HomeUnicodeString, FindResourceAs<Style>("ICommonFont"));
            DeviceMainGlypText = new GlyphText(null, DeviceMainUnicodeString, FindResourceAs<Style>("ICommonFont"));
            NewInstallationGlypText = new GlyphText(null, NewInstallationUnicodeString, FindResourceAs<Style>("ICommonFont"));
            ConfigureValveGlypText = new GlyphText(null, ConfigureValveUnicodeString, FindResourceAs<Style>("ICommonFont"));
            ResetCurrentDiagnosticsGlypText = new GlyphText(null, ResetCurrentDiagnosticsUnicodeString, FindResourceAs<Style>("ICommonFont"));
            CloneConfigurationGlyphText = new GlyphText(null, CloneConfigurationUnicodeString, FindResourceAs<Style>("FontAwesome"));
            AdvancedSettingsGlyphText = new GlyphText(null, AdvancedSettingsUnicodeString, FindResourceAs<Style>("ICommonFont"));
            VolumeSettingsGlyphText = new GlyphText(null, VolumeSettingsUnicodeString, FindResourceAs<Style>("ICommonFont"));
            WorkOrderDetailsGlyphText = new GlyphText(null, WorkOrderDetailsUnicodeString, FindResourceAs<Style>("ICommonFont"));
            RealTimeGlyphText = new GlyphText(null, RealTimeUnicodeString, FindResourceAs<Style>("ICommonFont"));
            WARNINGUnsynchronizedClock = FindResourceString("WARNINGUnsynchronizedClock");
            ReadingsArchiveGlyphText = new GlyphText(null, ArchiveUnicodeString, FindResourceAs<Style>("ICommonFont"));

            CommunicationManagementGlypText = new GlyphText(null, CommunicationManagementUnicodeString, FindResourceAs<Style>("ICommonFont"));
            PM1PushDataGlypText = new GlyphText(null, PM1PushDataUnicodeString, FindResourceAs<Style>("ICommonFont"));
            BatteryChangeGlypText = new GlyphText(null, BatteryChangeUnicodeString, FindResourceAs<Style>("ICommonFont"));
            FirmwareUpdateGlypText = new GlyphText(null, FirmwareUpdateUnicodeString, FindResourceAs<Style>("ICommonFont"));
            AboutGlypText = new GlyphText(null, AboutUnicodeString, ResourcesHelper.FindResourceAs<Style>("ICommonFont"));
            SettingsGlypText = new GlyphText(null, SettingsUnicodeString, ResourcesHelper.FindResourceAs<Style>("ICommonFont"));
            DataReadingsGlyphText = new GlyphText(null, DataReadingsUnicodeString, ResourcesHelper.FindResourceAs<Style>("ICommonFont"));
            BlueAccentLightBrush = FindResourceAs<SolidColorBrush>("BlueAccentLightBrush");
            BlueNormalBrush = FindResourceAs<SolidColorBrush>("BlueNormalBrush");
        }

        public static string FindResourceString(string resourceKey)
        {
            return Application.Current.FindResource(resourceKey).ToString();
        }

        public static object FindResource(object resourceKey)
        {
            return Application.Current.FindResource(resourceKey);
        }

        public static T FindResourceAs<T>(string resourceKey) where T : class
        {
            return Application.Current.FindResource(resourceKey) as T;
        }

        public static string NotInRangeMessageMask(decimal minValue, decimal maxValue)
        {
            return string.Format(FindResourceString("NotInRangeMask"), minValue, maxValue);
        }
    }
}