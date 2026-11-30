using RETIAMM.BL.TimeLine;
using RETIAMM.Commands;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Extensions;
using RETIAMM.Device;
using RETIAMM.Device.Communication;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using RETIAMM.Contracts.Apm;
using RETIAMM.CustomUI;

using RETIAMM.BL.Import;
using RETIAMM.Common.IValue;
using RETIAMM.Configuration;
using RETIAMM.BL.Devices;
using RETIAMM.TimeLine;
using RETIAMM.BL.Security;
using RETIAMM.Comm.Dlms;
using RETIAMM.Contracts.TimeLine;
namespace RETIAMM
{
    public class TestViewModel : RETIAMMViewModelBase
    {
        public TestViewModel()
            : this(null, null)
        {
        }

        public TestViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName)
        {
            Initialize();
            CreateCommands();
            AcceptChanges();


            //using (ServiceViewModel vmService = new ServiceViewModel(GetFirstAvailablePractice()))
            //{
            //    WindowHelper.ShowDialog<ServiceWindow, ServiceViewModel>(vmService);
            //}

            //TestData ex1 = new TestData { Age = 26, FirstName = "Test Ben", LastName = "Adrian" };
            //TestData ex2 = new TestData { Age = 26, FirstName = "Test Ben", LastName = "Adrian" };

            //List<TestData> sample = new List<TestData>();
            //sample.Add(ex1);
            //sample.Add(ex2);

            //using (LeakageTestViewModel vmLeakageTest = new LeakageTestViewModel(GetFirstAvailablePractice()))
            //{
            //    WindowHelper.ShowDialog<LeakageTestWindow, LeakageTestViewModel>(vmLeakageTest);
            //}

            ExecuteNewPractice();
            //ExecuteConfiguration();
            //  ExecuteInstallation();
            //ExecutePracticePerform();
            //RefreshDeviceContent2();

            //StartOfConventionalGasDay = new TimeSpan(23, 59, 0);
            ////StartOfConventionalGasDay = null;


            //DispatcherTimer tmr = new DispatcherTimer();
            //tmr.Tick += tmr_Tick;
            //tmr.Interval = TimeSpan.FromSeconds(5);
            //tmr.Start();

        }

        protected override void Initialize()
        {

        }

        private void PM1LogBookCapture()
        {
            //DLMSDevice ado = new DLMSDevice();

            //RETIAMM.Comm.Dlms.Types.PM1LogBookCaptureObjects capture = new Comm.Dlms.Types.PM1LogBookCaptureObjects(BuildSamplePM1LogBookCaptureObjects());

        }

        public object[] BuildSamplePM1LogBookCaptureObjects()
        {
            List<object> sampleEntry = new List<object>();

            sampleEntry.Add(1414134555);
            sampleEntry.Add(0);
            sampleEntry.Add(25);
            sampleEntry.Add(new byte[] { 227, 16, 23, 99, 69, 17, 16, 49 });
            sampleEntry.Add(56);
            sampleEntry.Add(new object[] { 0, 0 });
            sampleEntry.Add(0);
            sampleEntry.Add(0);

            return sampleEntry.ToArray();
        }

        private static BLPractice GetFirstAvailablePractice()
        {
            TimeLineModel timeLine = new TimeLineModel();
            timeLine.LoadActivePractices(onlyToBeCompleted: false);
            BLPractice practice = timeLine.Practices.First();
            return practice;
        }

        private void tmr_Tick(object sender, EventArgs e)
        {
            this.RaiseEndEdit();
        }

        private TimeSpan? _startOfConventionalGasDay;
        public TimeSpan? StartOfConventionalGasDay
        {
            get
            {
                return _startOfConventionalGasDay;
            }
            set
            {
                _startOfConventionalGasDay = value;
                OnPropertyChanged("StartOfConventionalGasDay");
                Dummy = _startOfConventionalGasDay != null ? _startOfConventionalGasDay.ToString() : null;
            }
        }

        private string _dummy;
        public string Dummy
        {
            get { return _dummy; }
            set
            {
                _dummy = value;
                OnPropertyChanged("Dummy");
            }
        }

        private ObservableCollectionEx<MenuItemViewModel> _menuItems2 = null;
        public ObservableCollectionEx<MenuItemViewModel> MenuItems2 { get { return _menuItems2; } }

        private void RefreshDeviceContent2()
        {
            BLPractice practice = GetFirstAvailablePractice();
            BLDeviceActivity activity = practice.CreateFakeActivity(DeviceActivityCauses.ReadDiagnostics);
            activity.DB.SDATE = DateTime.Now;

            activity.ResetSequence();

            using (DeviceOperationsOutcomeViewModel vmOutcome = new DeviceOperationsOutcomeViewModel(null, null, activity.Sequence))
            {
                WindowHelper.ShowDialog<DeviceOperationsOutcomeWindow, DeviceOperationsOutcomeViewModel>(vmOutcome);
            }
        }

        private void ExecuteConfiguration()
        {
            using (ConfigurationViewModel viewModel = new ConfigurationViewModel(null, null))
            {
                WindowHelper.ShowDialog<ConfigurationWindow, ConfigurationViewModel>(viewModel);
            }
        }

        private void ExecutePracticePerform()
        {
            BLPractice practice = GetFirstAvailablePractice();
            PracticePerformCommand cmdPerform = new PracticePerformCommand(() => practice, () => true);
            cmdPerform.Execute();
        }

        private void ExecuteNewPractice()
        {
            BLPractice newPractice = BLPractice.Create(UserContext.IDN, UserContext.KOP);
            PracticeViewModel vmPractice = new PracticeViewModel(null, null, newPractice);
            WindowHelper.ShowDialog<PracticeWindow, PracticeViewModel>(vmPractice);
        }

        private void ExecuteInstallation()
        {
            BLPractice practice = GetFirstAvailablePractice();

            //using (NewInstallationViewModel vmInstallation = new NewInstallationViewModel(null, null, practice))
            //{
            //    WindowHelper.ShowDialog<NewInstallationWindow, NewInstallationViewModel>(vmInstallation);
            //}
        }

        private void ExecuteValveConfiguration()
        {
            BLPractice practice = GetFirstAvailablePractice();

            //using (DeviceTalkerHolder deviceTalkerHolder = App.DeviceTalkerManager.Hold())
            //{
            //    practice.Device.RefreshContent(deviceTalkerHolder.Talker, practice.ValveConfigurationActivity, false);
            //}

            //using (ValveConfigurationViewModel vm = new ValveConfigurationViewModel(null, null, practice))
            //{
            //    bool result = WindowHelper.ShowDialog<ValveConfigurationWindow, ValveConfigurationViewModel>(vm) == true;
            //}
        }

        private void ExecuteCommTest()
        {
            BLPractice practice = GetFirstAvailablePractice();

            //using (CommunicationManagementViewModel vm = new CommunicationManagementViewModel(null, null, practice))
            //{
            //    WindowHelper.ShowDialog<CommunicationManagementWindow, CommunicationManagementViewModel>(vm);
            //}
        }

        public RelayCommand RefreshDeviceContentCommand { get; set; }
        public RelayCommand PracticePerformCommand { get; set; }
        public RelayCommand NewPracticeCommand { get; set; }
        public RelayCommand InstallationCommand { get; set; }
        public RelayCommand ValveConfigurationCommand { get; set; }
        public RelayCommand CommTestCommand { get; set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            RefreshDeviceContentCommand = new RelayCommand(() => RefreshDeviceContent2(), () => true);
            PracticePerformCommand = new RelayCommand(() => ExecutePracticePerform(), () => true);
            NewPracticeCommand = new RelayCommand(() => ExecuteNewPractice(), () => true);
            InstallationCommand = new RelayCommand(() => ExecuteInstallation(), () => true);
            ValveConfigurationCommand = new RelayCommand(() => ExecuteValveConfiguration(), () => true);
            CommTestCommand = new RelayCommand(() => ExecuteCommTest(), () => true);
            ReadConfigurationFromFileCommand = new RelayCommand(() => ReadConfigurationFromFile(), () => true);
        }

        private void ReadConfigurationFromFile()
        {
            string xmlFileNamePath = RETIAMM.Helpers.GuiHelper.BrowseForAnXmlFile();
            if (!xmlFileNamePath.IsNullOrWhiteSpace())
            {
                RETIAMMConfigTask taskConfig = new RETIAMMConfigTask(xmlFileNamePath);
                TaskResult<RetiAMMConfigOutcome> result = ProgressDialog.Execute("Get to the chooper", taskConfig);
                if (result.Exception != null)
                    MessageBoxEx.ShowError(result.Exception);


            }
        }

        protected override ObservableCollectionEx<MenuItemViewModel> OnCreateChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();

            RefreshContentMenuItem miRefreshContent = new RefreshContentMenuItem(this.RefreshDeviceContentCommand);
            childMenuItems.Add(miRefreshContent);

            AboutViewMenuItem m1 = new AboutViewMenuItem(this, null);
            AboutViewMenuItem m12 = new AboutViewMenuItem(this, null);
            AboutViewMenuItem m123 = new AboutViewMenuItem(this, null);
            ConfigurationViewMenuItem first = new ConfigurationViewMenuItem(this, () => true);

            m1.ChildMenuItems.Add(m12);
            m12.ChildMenuItems.Add(m123);

            miRefreshContent.ChildMenuItems.Add(m1);
            first.ChildMenuItems.Add(miRefreshContent);
            childMenuItems.Add(first);


            //MenuItemViewModel mi1 = new MenuItemViewModel();
            //MenuItemViewModel mi2 = new MenuItemViewModel();
            //MenuItemViewModel mi3 = new MenuItemViewModel();

            //_menuItems2 = new ObservableCollectionEx<MenuItemViewModel>(new List<MenuItemViewModel>() { mi1 });


            return childMenuItems;
        }

        public RelayCommand ReadConfigurationFromFileCommand { get; protected set; }
    }
}
