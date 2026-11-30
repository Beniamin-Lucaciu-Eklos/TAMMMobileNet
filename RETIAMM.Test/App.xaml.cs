using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Navigation;
using System.Xml;
using RETIAMM.BL.DBSchema;
using RETIAMM.BL.Import;
using RETIAMM.Properties;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.Commands;
using RETIAMM.Configuration;
using RETIAMM.Device;
using RETIAMM.Device.Communication;
using RETIAMM.TimeLine;
using RETIAMM.Security;
using RETIAMM.Helpers;
using RETIAMM.CustomUI;
using RETIAMM.Dictionaries;
using RETIAMM.Common.Events;
using RETIAMM.Comm.Layers;
using RETIAMM.BL.Settings;
using System.Diagnostics;
using RETIAMM.BL.Security;
using RETIAMM.BL.MDMServiceAMMReference;
using RETIAMM.MVVM.Helpers;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.BL;
using RETIAMM.BL.TimeLine;
using RETIAMM.BL.Export;
using RETIAMM.Common;
using RETIAMM.BL.Services;
using RETIAMM.BL.Devices;

namespace RETIAMM.Test
{
    public partial class App : Application
    {
        public const string Title = "RETIAMM";
        public const string MessageDeviceContentChanged = "DeviceContentChanged";
        public const string MessageMenuIsEnabledChanged = "MessageMenuIsEnabledChanged";

        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
                Application.Current.DispatcherUnhandledException += Current_DispatcherUnhandledException;

#if(DEBUG_TRACE_ON_FILE)
                TextWriterTraceListener listener = new TextWriterTraceListener("RETIAMM.log");
                Trace.AutoFlush = true;
                Trace.Listeners.Add(listener);
#endif
                Settings = new RETIAMMSettings();
                Settings.Load();
                TULogger.WriteInfo("Start application v{0}", AssemblyHelper.GetCurrentVersion());

                ApplyCulture(Settings.Culture);

#if(!DEBUG_FORCESMART)
                IsSmartMode = CFGNEGDB.IsSmartMode();
#else
                IsSmartMode = true;
#endif
                base.OnStartup(e);

                using (SingletonAppChecker singleton = new SingletonAppChecker())
                {
                    if (singleton.Status == SingletonAppChecker.StatusValues.AnotherInstanceIsRunningInAnotherSession)
                    {
                        MessageBoxEx.ShowInformation(ResourcesHelper.FindResourceString("AnotherApplicationInstanceIsRunningInAnotherSession"));
                    }
                    else if (singleton.Status == SingletonAppChecker.StatusValues.Hold)
                    {
#if (!DEBUG_SKIP_LOGIN)
                        DBSchemaUpdater dbUpdater = new DBSchemaUpdater();
                        dbUpdater.DoIt();
                        CommandLine = new CommandLineInfo();
#else
                        CommandLine = new CommandLineInfo(true);
                        string[] args = new string[] { "-usn", "giuseppe", "-pwd", "P@ssw0rd", "-idn", "045" };
                        //                    "-odl", @"C:\Dev\RetiNet Trespass\RetiAMMNet\Data Templates\InterventionsForImport.xml", 
                        //                    "-output", @"C:\Dev\RetiNet Trespass\RetiAMMNet\Data Templates\InterventionsForImportOutput.xml" };

                        CommandLine.Load(args);
#endif
                        Mediator.Instance.Register(this);

#if(DEBUG_RUNEARLYTESTWINDOW)

                        //using (SampleMiniDLViewModel vmSample = new SampleMiniDLViewModel())
                        //{
                        //    WindowHelper.ShowDialog<SampleMiniDLWindow, SampleMiniDLViewModel>(vmSample);
                        //}
          MessageBoxEx.ShowInformation("Something when wrong on the way", "Sample", "xxxxxxxxxxxxxxxxxx\r\nasdasdassssssssssssssssssssssssssssssssssssssssssssssssssssssssssssmotototototototot mottoto motto");
                MessageBoxEx.ShowError(new Exception("Bleah bleash bleah bleah bleah"), "Dummy Ex ");
                MessageBoxEx.ShowError("Dummy NoteDummy Note Dummy Note Dummy Note Dummy Note Dummy Note Dummy Note Dummy Note Dummy Note Dummy Note Dummy Note Dummy Note", "Dummy Ex");
                MessageBoxEx.ShowQuestion("Is this really important to test YES / NO ", "Important Test");
                MessageBoxEx.ShowQuestion("Is this really important to test YES / NO / CANCEL", "Important Test", true);
                              TestEarlyWindow wDeviceTest = new TestEarlyWindow();
                        wDeviceTest.ShowDialog();
                        return;
#endif

                        StartUI();
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex, ResourcesHelper.FindResourceString("ApplicationError"));
            }
            finally
            {
                ShutdownApplication();
            }
        }

        private void StartUI()
        {
          // TestControls testControls = new TestControls();
           // testControls.ShowDialog();

//            TestTimePickerView testTimePickerView = new TestTimePickerView();
//            testTimePickerView.ShowDialog();
        }

        //private bool EnsureInitialConfiguration()
        //{
        //    ConfigurationChecker checker = new ConfigurationChecker();
        //    while (true)
        //    {
        //        checker.DoIt();
        //        if (checker.Status != ConfigurationChecker.ConfigurationStatus.ConfigurationDone
        //            && checker.Status != ConfigurationChecker.ConfigurationStatus.ScheduledSynchronizationExpired)
        //        {
        //            if (!AskUserForConfiguration(checker.ErrorMessage))
        //                return false;
        //        }
        //        else
        //            return true;
        //    }
        //}

        //private void PerformScheduledSynchronization()
        //{
        //    ConfigurationChecker checker = new ConfigurationChecker();
        //    checker.DoIt();
        //    if (checker.Status == ConfigurationChecker.ConfigurationStatus.ScheduledSynchronizationExpired)
        //    {
        //        SynchronizeWithServerCommand cmdSync = new SynchronizeWithServerCommand(() => false, false, () => true);
        //        cmdSync.Execute();
        //    }
        //}

        //private bool AskUserForConfiguration(string errorMessage)
        //{
        //    if (MessageBoxEx.ShowQuestion(errorMessage + Environment.NewLine + ResourcesHelper.FindResourceString("MessageAskToContinue"), App.Title) == MessageBoxResult.Yes)
        //    {
        //        using (ConfigurationViewModel viewModel = new ConfigurationViewModel())
        //        {
        //            WindowHelper.ShowDialog<ConfigurationWindow, ConfigurationViewModel>(viewModel);
        //            return true;
        //        }
        //    }
        //    else
        //        return false;
        //}

        //private bool AuthenticateUser()
        //{
        //    bool isSuccesfullyLoggedIn = false;

        //    if (CommandLine.IsEnabled && CommandLine.IsValid)
        //    {
        //        LoginOutcomes loginOutcome = LoginViewModel.PerformLogin(CommandLine.Idn, CommandLine.Username, CommandLine.Password, true).Outcome;
        //        isSuccesfullyLoggedIn = loginOutcome == LoginOutcomes.Success;
        //    }

        //    if (!isSuccesfullyLoggedIn)
        //    {
        //        using (LoginViewModel loginViewModel = new LoginViewModel())
        //        {
        //            isSuccesfullyLoggedIn = WindowHelper.ShowDialog<LoginWindow, LoginViewModel>(loginViewModel) == true;
        //        }
        //    }

        //    return isSuccesfullyLoggedIn;
        //}

        //private bool RunTimeLine()
        //{
        //    if (CommandLine.IsEnabled && CommandLine.HasArgs)
        //    {
        //        ProcessApp2AppOdl();
        //        CommandLine.Clear();
        //    }

        //    TimeLineModel timeLine = new TimeLineModel();
        //    timeLine.LoadActivePractices(onlyToBeCompleted: false);

        //    //using (MainViewModel mainViewModel = new MainViewModel(timeLine))
        //    //{
        //    //    bool result = WindowHelper.ShowDialog<MainWindow, MainViewModel>(mainViewModel) == true;
        //    //    return result;
        //    //}
        //}

        //private bool RunAsSmart()
        //{
        //    PracticeModel fakePracticeModel = PracticeModel.Create(UserContext.IDN, UserContext.KOP);
        //    GDMModel model = GDMModelDB.GetEnableModel(UserContext.IDN, GDMModelDB.SmartModelName);

        //    if (model == null)
        //        return false;

        //    fakePracticeModel.Device.UpdateModel(model);

        //    using (PracticePerformViewModel vmPerform = new PracticePerformViewModel(fakePracticeModel))
        //    {
        //        WindowHelper.ShowDialog<PracticePerformWindow, PracticePerformViewModel>(vmPerform);
        //    }
        //    return false;
        //}

        //private void ProcessApp2AppOdl()
        //{
        //    try
        //    {
        //        if (CommandLine.IsEnabled
        //            && CommandLine.IsValid
        //            && CommandLine.HasOdl
        //            && CFGNEGDB.WorkForceModuleEnabled(UserContext.IDN))
        //        {
        //            TimeLineModel timeLine = new TimeLineModel();
        //            timeLine.ImportPractices(CommandLine.OdlPathFileName);
        //        }
        //    }
        //    catch
        //    {
        //        //EX99: make output 
        //    }
        //}

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = e.ExceptionObject as Exception;
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex, ResourcesHelper.FindResourceString("ApplicationError"));
            }
            catch
            {
                //nothing to do
            }
        }

        private void Current_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                TULogger.WriteError(e.Exception);
                MessageBoxEx.ShowError(e.Exception, ResourcesHelper.FindResourceString("ApplicationError"));
            }
            catch
            {
                //nothing to do
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                base.OnExit(e);               
                Mediator.Instance.Unregister(this);
            }
            catch
            {
                //intentionally empty
            }
        }

        public static void ShutdownApplication()
        {
            if (Application.Current != null)
            {
                Application.Current.Shutdown();
            }
        }

        public static RETIAMMSettings Settings { get; protected set; }

        //public static DeviceTalkerManager DeviceTalkerManager { get; protected set; }

        private void ApplyCulture(string culture)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(culture);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(culture);
            RETIAMMDictionary.Compose(culture);
            ResourcesHelper.BuildCache();
        }

        private void CreateTalker()
        {
#if (!DLMS_DEMO_WRITER)
            ////DeviceTalkerManager = new DeviceTalkerManager(() => CreatePhysicalLayer());
#else
            DeviceTalkerManager = new DeviceTalkerManager (() =>
            {
                DemoWriterSerialLayer dwsl = new DemoWriterSerialLayer(App.Settings.OpticalProbePort, @"c:\SerialLogLayer.xml");
                return dwsl;
            });
#endif
        }

//        private IConnectableLowerLayer CreatePhysicalLayer()
//        {
//            IConnectableLowerLayer physicalLayer;

//#if (!DLMS_DEMO)
//            string comPortName = App.Settings.OpticalProbePort;
//            physicalLayer = new SerialLayer(comPortName);
//#else
//            //DemoData sampleData = DemoData.Create(@"Data\DemoPhysicalLayer20140622Firmware1.05.xml");
//            //DemoData sampleData = DemoData.Create(@"Data\DemoPhysicalLayer20140708Firmware1.10.xml");
//            //DemoData sampleData = DemoData.Create(@"Data\DemoPhysicalLayer20140714Firmware1.11.xml");
//            //DemoData sampleData = DemoData.Create(@"Data\DemoPhysicalLayer20140718Firmware1.12.xml");
//            //DemoData sampleData = DemoData.Create(@"Data\DemoPhysicalLayer20140729Firmware1.15.xml");
//            DemoData sampleData = DemoData.Create(@"Data\DemoPhysicalLayer20140731Firmware1.16.xml");

//            physicalLayer = new DemoPhysicalLayer(sampleData);
//#endif

//            return physicalLayer;
//        }

//        private void DisposeTalker()
//        {
//            if (DeviceTalkerManager != null)
//            {
//                DeviceTalkerManager.Dispose();
//            }
//        }

        private CommandLineInfo CommandLine { get; set; }

        public static WebServiceStatus WebServiceStatus { get; set; }

        [MediatorMessageSink]
        public void OnNotifyWebServiceStatusChanged(WebServiceStatus webServiceStatus)
        {
            this.Dispatch(() => { App.WebServiceStatus = webServiceStatus; });
        }

        public static bool IsSmartMode { get; set; }
    }
}
