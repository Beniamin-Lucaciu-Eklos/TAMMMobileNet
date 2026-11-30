#if (DEBUG)
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using RETIAMM.Common.Events;
using RETIAMM.MVVM.Helpers;
using System.Windows.Markup;
using System.Globalization;
using System.Diagnostics;
using System.Collections.ObjectModel;
using RETIAMM.Common.IValue;
using System.Linq.Expressions;
using RETIAMM.Extensions;
using RETIAMM.Comm;
using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.App2App;
using RETIAMM.BL.Settings;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.BL.Import;
using System.IO.Ports;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.BL.Devices.Readings;
using RETIAMM.BL.Helpers;
using RETIAMM.Contracts.Devices.Readings.Trace;
using RETIAMM.Device.ViewModels;
using RETIAMM.Device.Views;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Synchronization;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Common.Observable;
using RETIAMM.Common.Extensions;

namespace RETIAMM
{
    /// <summary>
    /// Interaction logic for TestEarlyWindow.xaml
    /// </summary>
    public partial class TestEarlyWindow
    {
        public TestEarlyWindow()
        {
            InitializeComponent();

            // SynchronizationATCHAndShucar();
            //// TestATCAndShucar();
            // TestFolderOpener();

            // LastDeviceConnectionWithWebServiceViewDialog();

            // TestSavingInDataReadings();
            // TestXmlImport();
            // TestValveConfigurationPGVFlags();
            Early = new EarlyViewModel(null, "Early");
            DataContext = Early;
        }

        private void SynchronizationATCHAndShucar()
        {

        }

        private void TestATCAndShucar()
        {
            ATC atc = new ATC
            {
                IDN = "0AF",
                KATC = "00167",
                TATC = 20,
                DESA = "This is desa 1"
            };
            ATCDB.Save(atc);

            var atcSaved = ATCDB.LoadBy(atc.IDN, atc.KATC);
            System.Diagnostics.Debug.WriteLine("atc is saved ? " + (atc != null));

            atcSaved.TATC = 30;
            ATCDB.Save(atcSaved);
            var atchUpdated = ATCDB.LoadBy(atc.IDN, atc.KATC);
            System.Diagnostics.Debug.WriteLine("atc property TATC is equal to 30 ? " + (atchUpdated.TATC == 30));

            var atcRecords = ATCDB.LoadAll();
            System.Diagnostics.Debug.WriteLine("atc records count " + atcRecords.Count);

            SHUCAR shuCAR = new SHUCAR
            {
                IDN = "0AF",
                COST = "001",
                IDCARSH = "00001",
                DESS = "This is simple dess 1"
            };
            SHUCARDB.Save(shuCAR);

            var shuCARSaved = SHUCARDB.LoadBy(shuCAR.IDN, shuCAR.COST, shuCAR.IDCARSH);
            System.Diagnostics.Debug.WriteLine("shuCAR is saved ? " + (shuCARSaved != null));

            shuCARSaved.DESS = "This is simple dess 2";
            SHUCARDB.Save(shuCARSaved);
            var shuCARUpdated = SHUCARDB.LoadBy(shuCAR.IDN, shuCAR.COST, shuCAR.IDCARSH);
            System.Diagnostics.Debug.WriteLine("shuCAR dess was updated with This is simple dess 2 ? " + (shuCARUpdated.DESS == "This is simple dess 2"));

            var shuCARRecords = SHUCARDB.LoadAll();
            System.Diagnostics.Debug.WriteLine("shuCAR records count " + atcRecords.Count);
        }

        private void TestFolderOpener()
        {
            string message = ResourcesHelper.FindResourceString("OperationCompleted");
            MessageBoxFolderOpener.Show(this, message, null, @"C:\");

            MessageBoxFolderOpener.Show(this, message, null, @"C:\doesntExist");
        }

        private void LastDeviceConnectionWithWebServiceViewDialog()
        {
            var workOrder = BLWorkOrder.Create<BLWorkOrder>(App.UserContext.IDN, App.UserContext.KOP, null);
            using (LastDeviceConnectionWithSACViewModel vmLastMDMConnections = new LastDeviceConnectionWithSACViewModel(null, "LastDeviceConnectionWithWebService", workOrder.Device))
            {
                WindowHelper.ShowDialog<LastDeviceConnectionWithSACView, LastDeviceConnectionWithSACViewModel>(null, vmLastMDMConnections);
            }
        }

        private void TestSavingInDataReadings()
        {
            var dailyLoadProfile = TestDailyLoadProfile();
            var testEnrolledDetectedModel = TestEnrolledDetectedModel();
            var ctrMetrological = TestCtrMetrologicalEvent();
            var readingEventLog = TestReadingEventLog();

            var itemsNotUploadOnServer = DataReadingDB.SearchFor(false);
            var itemsUploadOnServer = DataReadingDB.SearchFor(true);
            var allItems = DataReadingDB.SearchFor(null);
        }

        private DailyLoadProfileXmlArray TestDailyLoadProfile()
        {
            var dailyLoadProfileXmlArray = new DailyLoadProfileXmlArray();
            dailyLoadProfileXmlArray.DailyLoadProfileReadings = Enumerable.Range(0, 10)
                .Select(x => new DailyLoadProfileReading
                {
                    TotalVolumeUnderAlarmUnitMeasure = Math.Pow(x, 2),
                    VolumeUnitMeasure = x + 2,
                    LocalTime = DateTime.Now.AddDays(x),
                }).ToList();


            DataReading dr = new DataReading();
            dr.SDATE = DateTime.Now;
            dr.EDATE = DateTime.Now.AddDays(2);
            dr.Type = DataReadingsTypes.DailyLoadProfile;
            //dr.XmlContent = XmlDocumentHelper.SerializeToXMLString(dailyLoadProfileXmlArray, true);
            DataReadingDB.Save(dr);

            var elementRead1 = DataReadingDB.LoadBy(1);
            return XmlDocumentHelper.DeserializeFromXMLString<DailyLoadProfileXmlArray>(elementRead1.XmlContent);
        }

        private EnrollingDetectedListModelXmlArray TestEnrolledDetectedModel()
        {
            var enrollingDetectedListModelXmlArray = new EnrollingDetectedListModelXmlArray();
            enrollingDetectedListModelXmlArray.EnrollingDetectedListModels = Enumerable.Range(0, 10)
                .Select(x => new EnrollingDetectedListModel
                {
                    PeerLdn = string.Format("LDN {0}", x),
                }).ToList();
            DataReading dr2 = new DataReading();
            dr2.SDATE = DateTime.Now.AddDays(1);
            dr2.EDATE = DateTime.Now.AddDays(3);
            dr2.Type = DataReadingsTypes.EnrollingDetectedListModel;
            dr2.FUploadOnServer = true;
            //dr2.XmlContent = XmlDocumentHelper.SerializeToXMLString(enrollingDetectedListModelXmlArray, true);
            DataReadingDB.Save(dr2);

            var elementRead2 = DataReadingDB.LoadBy(2);
            return XmlDocumentHelper.DeserializeFromXMLString<EnrollingDetectedListModelXmlArray>(elementRead2.XmlContent);
        }

        private ReadingCtrMetrologicalEventXmlArray TestCtrMetrologicalEvent()
        {
            var readingCtrMetrologicalEventXmlArray = new ReadingCtrMetrologicalEventXmlArray();
            readingCtrMetrologicalEventXmlArray.ReadingCtrMetrologicalEvents = Enumerable.Range(0, 10)
                .Select(x => new ReadingCtrMetrologicalEvent
                {

                }).ToList();

            DataReading dr3 = new DataReading();
            dr3.SDATE = DateTime.Now.AddDays(2);
            dr3.EDATE = DateTime.Now.AddDays(5);
            dr3.Type = DataReadingsTypes.CtrMetrologicalEvent;
            dr3.FUploadOnServer = true;
            //dr3.XmlContent = XmlDocumentHelper.SerializeToXMLString(readingCtrMetrologicalEventXmlArray, true);
            DataReadingDB.Save(dr3);

            var elementRead3 = DataReadingDB.LoadBy(3);
            return XmlDocumentHelper.DeserializeFromXMLString<ReadingCtrMetrologicalEventXmlArray>(elementRead3.XmlContent);
        }

        private ReadingEventLogXmlArray TestReadingEventLog()
        {
            var readingEventLogXmlArray = new ReadingEventLogXmlArray();
            readingEventLogXmlArray.ReadingEventLogs = Enumerable.Range(0, 10)
                .Select(x => new ReadingEventLog
                {

                }).ToList();
            DataReading dr4 = new DataReading();
            dr4.SDATE = DateTime.Now.AddDays(2);
            dr4.EDATE = DateTime.Now.AddDays(5);
            dr4.Type = DataReadingsTypes.CtrMetrologicalEvent;
            dr4.FUploadOnServer = true;

            //dr4.XmlContent = XmlDocumentHelper.SerializeToXMLString(readingEventLogXmlArray, true);
            DataReadingDB.Save(dr4);

            var elementRead4 = DataReadingDB.LoadBy(4);
            return XmlDocumentHelper.DeserializeFromXMLString<ReadingEventLogXmlArray>(elementRead4.XmlContent);
        }

        private void TestXmlImport()
        {
            App2AppWorkOrder workOrder = BLWorkOrder.Import<App2AppWorkOrder>(App.App2App.ParametersData.Idn,
                                                                                App.App2App.ParametersData.Username,
                                                                                App.App2App.ParametersData.ODLPathFileName,
                                                                                RETIAMMSettings.Instance.DataTemplatePath,
                                                                                DeviceActivityCauses.ReadDiagnostics);

            Organizer organizerForImport = workOrder.Organizer.ShallowCopy();
            IOrganizerRows activityDBForImport = workOrder.Activities.First().DB.ShallowCopy();
            ConfigurationXmlImporter importer = XmlImporterFactory.CreateConfigurationXmlImporter(App.App2App.ParametersData.ODLPathFileName, organizerForImport, activityDBForImport);
            importer.DoIt();


        }

        private void TestValveConfigurationPGVFlags()
        {
            Debug.WriteLine("Test 1");
            //TestValveConfigurationPGV test1 = new TestValveConfigurationPGV(511);
            //test1.RunTestWriteToOutput();

            Debug.WriteLine("Test 2");
            //TestValveConfigurationPGV test2 = new TestValveConfigurationPGV(64);
            //test2.RunTestWriteToOutput();

            Debug.WriteLine("Test 3");
            //TestValveConfigurationPGV test3 = new TestValveConfigurationPGV(3);
            //test3.RunTestWriteToOutput();

            Debug.WriteLine("Test 4");
            //TestValveConfigurationPGV test4 = new TestValveConfigurationPGV(800);
            //test4.RunTestWriteToOutput();
        }

        private void TestEarlyWindow_Loaded(object sender, RoutedEventArgs e)
        {
        }


        public EarlyViewModel Early { get; protected set; }
    }

    public class EarlyViewModel : RETIAMMViewModelBase
    {
        public EarlyViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            SetupValidations();
            Bind();
        }

        protected override void Initialize()
        {
            Sensor1UpThreshold = new RETIAMMValueInfo<string>(this, "Sensor1UpThreshold");
            Sensor1UpThreshold.SetValue("Sensor1UpThreshold");

            this.AddValidationForMismatch(() => this.Sensor1UpThreshold)
            .When(() =>
            {
                bool isMismatch = Sensor1UpThreshold.Value != "pippo";
                return isMismatch;
            });

            MeasurePointAttribute = new RETIAMMValueInfo<KVStringPair>(this, "MeasurePointAttribute");

            var atcs = ATCDB.SearchFor("");
            MeasurePointAttributes = atcs.CreateObservable(atc => new KVStringPair(atc.TATC.ToString(CultureInfo.InvariantCulture), atc.DESA), withEmptyItem: true);

            IsClockSynchronization = new RETIAMMValueInfo<bool>(this, "IsClockSynchronization");
            IsEventLogCleared = new RETIAMMValueInfo<bool>(this, "IsEventLogCleared");
            ClockSynchronizationIntervalDates = new DateIntervalViewModel(this, "ClockSynchronizationIntervalDates", IsClockSynchronization);
            EventLogClearedIntervalDates = new DateIntervalViewModel(this, "EventLogClearedIntervalDates", IsEventLogCleared);

            DefaultTestDuration = new RETIAMMValueInfo<TimeSpan?>(this, "DefaultTestDuration");
            MinutesSecondsTestDuration = new RETIAMMValueInfo<TimeSpan?>(this, "MinutesSecondsTestDuration");
            HoursMinutesTestDuration = new RETIAMMValueInfo<TimeSpan?>(this, "HoursMinutesTestDuration");

            TestDateWithTimePickerHours = new DateWithHoursMinutesViewModel(this, "TestDateWithTimePickerHours", true);
            IsTestIntervalDateTimesEnabled = new RETIAMMValueInfo<bool>(this, "IsTestIntervalDateTimesEnabled");
            TestIntervalDateTimes = new DateTimeIntervalViewModel(this, "TestIntervalDateTimes", IsTestIntervalDateTimesEnabled, true);
        }

        private void SetupValidations()
        {
            ClockSynchronizationIntervalDates.SetupValidations(this, true);
            EventLogClearedIntervalDates.SetupValidations(this, true);

            this.AddValidationForFatal(() => DefaultTestDuration)
                .When(() => DefaultTestDuration.Value == null);

            this.AddValidationForFatal(() => MinutesSecondsTestDuration)
               .When(() => MinutesSecondsTestDuration.Value == null);

            this.AddValidationForFatal(() => HoursMinutesTestDuration)
            .When(() => HoursMinutesTestDuration.Value == null);

            TestDateWithTimePickerHours.SetupValidations(this, () => true, true);
            TestIntervalDateTimes.SetupValidations(this, true);
        }

        protected override void Bind()
        {
            base.Bind();

            DefaultTestDuration.SetValue(TimeSpan.FromSeconds(1200));
            MinutesSecondsTestDuration.SetValue(null);
            HoursMinutesTestDuration.SetValue(null);

            TestDateWithTimePickerHours.SetFullDateTime(DateTime.Now);
            TestIntervalDateTimes.Bind(DateTime.Now, DateTime.Now.AddDays(-2));

            Validate();
        }

        public RETIAMMValueInfo<string> Sensor1UpThreshold { get; protected set; }

        public KvpStringObservableCollection MeasurePointAttributes { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> MeasurePointAttribute { get; protected set; }

        public string MeasurePointAttributeNewItem
        {
            get { return MeasurePointAttribute.Value.With(x => x.Value); }
            set
            {
                if (!value.IsNullOrEmpty()
                    && !MeasurePointAttributes.Any(kvp => kvp.Key == value))
                {
                    var kvp = new KVStringPair(value, value);
                    MeasurePointAttributes.Add(kvp);
                    MeasurePointAttribute.SetValue(kvp);
                }
            }
        }

        public RETIAMMValueInfo<bool> IsClockSynchronization { get; protected set; }

        public DateIntervalViewModel ClockSynchronizationIntervalDates { get; protected set; }

        public RETIAMMValueInfo<bool> IsEventLogCleared { get; protected set; }

        public DateIntervalViewModel EventLogClearedIntervalDates { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> DefaultTestDuration { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> MinutesSecondsTestDuration { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> HoursMinutesTestDuration { get; protected set; }

        public DateWithHoursMinutesViewModel TestDateWithTimePickerHours { get; protected set; }

        public RETIAMMValueInfo<bool> IsTestIntervalDateTimesEnabled { get; protected set; }

        public DateTimeIntervalViewModel TestIntervalDateTimes { get; protected set; }
    }
}
#endif