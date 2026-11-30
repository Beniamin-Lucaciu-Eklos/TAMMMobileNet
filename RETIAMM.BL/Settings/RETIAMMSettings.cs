using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TAFramework.Configuration;
using TUFramework.DataAccessLayer;
using RETIAMM.Common.Extensions;
using System.Globalization;
using SimpleOrm;
using System.Windows.Forms;
using RETIAMM.BL.DBSchema;

namespace RETIAMM.BL.Settings
{
    public sealed class RETIAMMSettings
    {
        private static readonly RETIAMMSettings _instance = new RETIAMMSettings();

        public const string ApplicationFilename = "RETIAMM.exe";
        public const string DefaultDatabaseFileName = "twsRETIAMM.sdf";
        private const string DefaultCulture = "it-IT";

        public const int MaxDeviceDateTimeDeviationMinutes = 60;

        private const string OpticalProbePortParam = "OPP";
        private const string OpticalProbePortDescParam = "Optical Probe Port";
        public const string RETIAMMServiceAddressParam = "URLM";
        private const string RETIAMMServiceAddressDescParam = "RETIAMMService Address";
        private const string WorkOrdersImportFilesPathParam = "IIFP";
        private const string ConfigurationImportFilesPathParam = "CIFP";
        private const string UpdateInfoAziendaDaysIntervalParam = "UIDI";
        private const string UpdateInfoAziendaDaysIntervalDescParam = "UpdateInfoAziendaDaysInterval";
        private const string LastUpdateInfoAziendaDateTimeParam = "LUDI";
        private const string LastUpdateInfoAziendaDateTimeDescParam = "LastUpdateInfoAziendaDateTime";
        private const string ExportPathParam = "EXPP";
        private const string ExportPathDescParam = "ExportPath";

        public const int DefaultCancelOverallTimeout = 8000;

        private object _syncRoot = new object();
        private RETIAMMAppSettings _appSettings;
        private string _exportPath;

        private RETIAMMSettings()
        {
            Load();
        }

        public static RETIAMMSettings Instance { get { return _instance; } }

        public void EnsureInstanceCreation()
        {
            //dummy method to allow callers to ensure instance creation
        }

        private void Load()
        {
            _appSettings = new RETIAMMAppSettings();
            _appSettings.Load();

            WorkingPath = Path.Combine("c:\\", this.ApplicationName);

            LogPath = Path.Combine(WorkingPath, "Log");
            Directory.CreateDirectory(LogPath);

            DataPath = Path.Combine(WorkingPath, "Data");
            Directory.CreateDirectory(DataPath);

            OutputPath = Path.Combine(DataPath, "Output");
            Directory.CreateDirectory(OutputPath);

            ImportPath = Path.Combine(DataPath, "Import");
            Directory.CreateDirectory(ImportPath);

            _exportPath = BuildAndCreateDefaultExportPath();

            FirmwarePath = Path.Combine(DataPath, "Firmware");
            Directory.CreateDirectory(FirmwarePath);

            DataTemplatePath = Path.Combine(Application.StartupPath, "DataTemplate");

            UsePreviousVersionsWorkingPathIfNeeded();

            DBSchemaUpdater.InstallDatabaseIfMissing(DataPath, DataTemplatePath, DefaultDatabaseFileName);

            string env = Assembly.GetExecutingAssembly().FullName;
            MultiDataProvider.SetActiveProvider(env, _appSettings.Database.UserName, _appSettings.Database.Password,
                                                    Path.Combine(DataPath, DefaultDatabaseFileName),
                                                    _appSettings.Database.Catalog, _appSettings.Database.DataProviderName, null);

            OpticalProbePort = PropertiesDB.LoadBy(OpticalProbePortParam).With(x => x.VALPARAM);
            RETIAMMServiceAddress = PropertiesDB.LoadBy(RETIAMMServiceAddressParam).With(x => x.VALPARAM);
            WorkOrdersImportFilesPath = PropertiesDB.LoadBy(WorkOrdersImportFilesPathParam).With(x => x.VALPARAM);
            ConfigurationImportFilesPath = PropertiesDB.LoadBy(ConfigurationImportFilesPathParam).With(x => x.VALPARAM);

            DateTime? dateTime = PropertiesDB.LoadBy(LastUpdateInfoAziendaDateTimeParam).With(x => x.VALPARAM).UnpackDateTime() ?? DateTime.MinValue;
            this.LastUpdateInfoAziendaDateTime = dateTime.Value;

            int daysInterval = 1;
            int.TryParse(PropertiesDB.LoadBy(UpdateInfoAziendaDaysIntervalParam).With((Properties x) => x.VALPARAM), out daysInterval);
            UpdateInfoAziendaDaysInterval = daysInterval > 1 ? daysInterval : 1;
        }

        private string BuildAndCreateDefaultExportPath()
        {
            string exportPath = Path.Combine(DataPath, "Export");
            Directory.CreateDirectory(exportPath);
            return exportPath;
        }

        private string GetExportPathOrCreateDefault()
        {
            string exportPath = PropertiesDB.LoadBy(ExportPathParam).With(x => x.VALPARAM);
            if (!Directory.Exists(exportPath))
                exportPath = BuildAndCreateDefaultExportPath();
            return exportPath;
        }

        public void Save()
        {
            lock (_syncRoot)
            {
                SaveLastUpdateInfoAziendaDateTime(this.LastUpdateInfoAziendaDateTime);
                PropertiesDB.Save(new Properties() { PARAM = UpdateInfoAziendaDaysIntervalParam, DESPARAM = UpdateInfoAziendaDaysIntervalDescParam, VALPARAM = this.UpdateInfoAziendaDaysInterval.ToString() });
                PropertiesDB.Save(new Properties() { PARAM = OpticalProbePortParam, DESPARAM = OpticalProbePortDescParam, VALPARAM = OpticalProbePort });
                PropertiesDB.Save(new Properties() { PARAM = RETIAMMServiceAddressParam, DESPARAM = RETIAMMServiceAddressDescParam, VALPARAM = RETIAMMServiceAddress });
                SaveExportPath();
                _appSettings.Save();
                _appSettings.Load();
            }
        }

        public void SaveLastUpdateInfoAziendaDateTime(DateTime value)
        {
            this.LastUpdateInfoAziendaDateTime = value;
            PropertiesDB.Save(new Properties() { PARAM = LastUpdateInfoAziendaDateTimeParam, DESPARAM = LastUpdateInfoAziendaDateTimeDescParam, VALPARAM = this.LastUpdateInfoAziendaDateTime.PackDateTime() });
        }

        private void SaveExportPath()
        {
            PropertiesDB.Save(new Properties { PARAM = ExportPathParam, DESPARAM = ExportPathDescParam, VALPARAM = _exportPath });
        }

        public string ApplicationName { get { return _appSettings.ApplicationName; } }

        public string WorkingPath { get; private set; }
        public string DataPath { get; private set; }
        public string ImportPath { get; private set; }

        public string ExportPath
        {
            get
            {
                _exportPath = GetExportPathOrCreateDefault();
                return _exportPath;
            }
            set { _exportPath = value; }
        }
        public string OutputPath { get; private set; }
        public string FirmwarePath { get; private set; }
        public string LogPath { get; private set; }
        public string DataTemplatePath { get; private set; }

        public DatabaseSettings Database { get { return _appSettings.Database; } }

        public string Culture { get { return _appSettings.Culture; } }

        public int UpdateInfoAziendaDaysInterval { get; private set; }

        public DateTime LastUpdateInfoAziendaDateTime { get; private set; }

        public bool IsScheduledSynchExpired { get { return (DateTime.Now - this.LastUpdateInfoAziendaDateTime).Days >= this.UpdateInfoAziendaDaysInterval; } }

        public bool IsInitialSynchronizationNeeded { get { return LastUpdateInfoAziendaDateTime == DateTime.MinValue; } }

        public string OpticalProbePort { get; set; }

        public string RETIAMMServiceAddress { get; set; }

        public string WorkOrdersImportFilesPath { get; set; }

        public string ConfigurationImportFilesPath { get; set; }

        private void UsePreviousVersionsWorkingPathIfNeeded()
        {
            const string previousVersionsWorkingPath = "c:\\RETIAMM-ClientV2";
            if (!Directory.Exists(WorkingPath) && Directory.Exists(previousVersionsWorkingPath))
            {
                Directory.Move(previousVersionsWorkingPath, WorkingPath);
            }
        }

        private class RETIAMMAppSettings : AppSettings
        {
            public void Load()
            {
                EnsureConfiguration();

                KeyValueConfigurationCollection appSettings = Configuration.AppSettings.Settings;

                this.ApplicationName = ReadValue(appSettings, "ApplicationName") ?? "RETIAMM";

                this.Culture = ReadValue(appSettings, LAYOUT_CULTUREINFO) ?? DefaultCulture;

                LoadDatabaseSettings(appSettings);
            }

            public new void Save()
            {
                EnsureConfiguration();

                Configuration.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }

            private void EnsureConfiguration()
            {
                if (Configuration == null)
                {
                    var configFilePath = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath;
                    var configFile = new ExeConfigurationFileMap { ExeConfigFilename = configFilePath };
                    Configuration = ConfigurationManager.OpenMappedExeConfiguration(configFile, ConfigurationUserLevel.None);
                }
            }

            private void LoadDatabaseSettings(KeyValueConfigurationCollection appSettings)
            {
                Database = new DatabaseSettings();
                Database.Server = ReadValue(appSettings, DB_SERVER);
                Database.Catalog = ReadValue(appSettings, DB_NAME);
                Database.UserName = ReadValue(appSettings, DB_USER);

                Database.CommandTimeout = ReadIntValue(appSettings, COMMAND_TIMEOUT, 1800);
                if (Database.CommandTimeout <= 0 || Database.CommandTimeout == 60)
                    Database.CommandTimeout = 1800;

                Database.Password = CAProtectedConfigurationProvider.DecryptString(ReadValue(appSettings, DB_PASSWORD));
                Database.DataProviderName = ReadValue(appSettings, DB_PROVIDER);
            }

            private uint ReadUIntValue(KeyValueConfigurationCollection settings, string key, uint defaultValue)
            {
                uint value;
                return uint.TryParse(ReadValue(settings, key), System.Globalization.NumberStyles.Any, CultureInfo.InvariantCulture, out value) ? value : defaultValue;
            }

            private int ReadIntValue(KeyValueConfigurationCollection settings, string key, int defaultValue)
            {
                int value;
                return int.TryParse(ReadValue(settings, key), NumberStyles.Any, CultureInfo.InvariantCulture, out value) ? value : defaultValue;
            }

            private bool ReadBoolValue(KeyValueConfigurationCollection settings, string key, bool defaultValue)
            {
                bool value;
                return bool.TryParse(ReadValue(settings, key), out value) ? value : defaultValue;
            }

            public Configuration Configuration { get; protected set; }

            public string ApplicationName { get; protected set; }

            public string Culture { get; protected set; }
        }
    }
}