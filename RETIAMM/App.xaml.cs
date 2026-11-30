using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using RETIAMM.Commands;
using RETIAMM.Configuration;
using RETIAMM.WorkOrder;
using RETIAMM.Security;
using RETIAMM.MVVM.Helpers;
using RETIAMM.CustomUI;
using RETIAMM.Common.Events;
using RETIAMM.BL.Settings;
using System.Diagnostics;
using RETIAMM.BL.Security;
using RETIAMM.Common.Extensions;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.BL.Services;
using RETIAMM.BL.App2App;
using RETIAMM.MVVM.Views;
using RETIAMM.Contracts.Apm;
using RETIAMM.Comm;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using RETIAMM.Helpers;
using RETIAMM.BL.DBSchema;
using RETIAMM.BL.Devices.Models;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Common.Security;
using System.Globalization;
using RETIAMM.Common.Helpers;

namespace RETIAMM
{
    public partial class App : Application
    {
        public const string MessageConfigurationChanged = "MessageConfigurationChanged";
        public const string MessageDeviceRefreshContent = "MessageDeviceRefreshContent";
        public const string MessageDeviceContentChanged = "MessageDeviceContentChanged";
        public const string MessageCloseView = "MessageCloseView";
        public const string MessagePendingActivityStartCountdown = "MessagePendingActivityStartCountdown";
        public const string MessagePendingActivityStopCountdown = "MessagePendingActivityStopCountdown";
        public const string MessagePendingActivityEnd = "MessagePendingActivityEnd";

        protected override void OnStartup(StartupEventArgs e)
        {
            //if (!Debugger.IsAttached)
            //    Debugger.Launch();
            //else
            //    Debugger.Break();

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            Application.Current.DispatcherUnhandledException += Current_DispatcherUnhandledException;
            CloseViewResult closeResult = CloseViewResult.ExitApplication;

            try
            {
                TULogger.WriteInfo("Start application v{0}", AssemblyHelper.GetCurrentVersion());

                Settings.EnsureInstanceCreation();

                UserContext = new UserContext();

                CultureHelper.ApplyCulture(false);
                ApplyCustomStyles();

                base.OnStartup(e);

                foreach (var arg in Environment.GetCommandLineArgs())
                {
                    TULogger.WriteInfo(arg);
                }

                CommandLine = new CommandLineInfo();

                if (!RETIAMMDebug.DEBUG_APP2APP)
                    CommandLine.Load();
                else
                    DebugPreLoadCommandLine();

                if (IsForInternalTest())
                {
                    CultureHelper.ApplyCulture(true);
                    MessageBoxEx.ShowInformation("WARNING: This version (" + AssemblyHelper.GetCurrentVersion() + ") is for internal use only.\r\n-------- DO NOT distribute --------");
                }

                App2App = new App2AppInfo();
                App2App.Load(App.Settings.OutputPath,
                                CommandLine.Arguments[CommandLineArg.WFACode],
                                CommandLine.Arguments[CommandLineArg.Username],
                                CommandLine.Arguments[CommandLineArg.Password],
                                CommandLine.Arguments[CommandLineArg.ActivityCause],
                                CommandLine.Arguments[CommandLineArg.SerialNumber],
                                CommandLine.Arguments[CommandLineArg.Pdr],
                                CommandLine.Arguments[CommandLineArg.OdlPathFileName],
                                CommandLine.Arguments[CommandLineArg.OutputPathFileName],
                                CommandLine.Arguments[CommandLineArg.SimPin],
                                CommandLine.Arguments[CommandLineArg.SimTel],
                                CommandLine.Arguments[CommandLineArg.Apn],
                                CommandLine.Arguments[CommandLineArg.ApnUser],
                                CommandLine.Arguments[CommandLineArg.ApnPassword]);

                if (!App2App.Status.HasErrors || App2App.Status.Result == App2AppStatusValues.MissingLicence)
                {
                    using (SingletonAppChecker singleton = new SingletonAppChecker())
                    {
                        if (singleton.Status == SingletonAppChecker.StatusValues.AnotherInstanceIsRunningInAnotherSession)
                        {
                            string errorMessage = ResourcesHelper.FindResourceString("AnotherApplicationInstanceIsRunningInAnotherSession");

                            if (App2App.IsApplicable)
                            {
                                App2App.Status.SetValues(App2AppStatusValues.FatalError, errorMessage);
                            }

                            MessageBoxEx.ShowInformation(errorMessage);
                        }
                        else if (singleton.Status == SingletonAppChecker.StatusValues.Hold)
                        {
                            if (!RETIAMMDebug.DEBUG_SKIP_LOGIN)
                            {
                                DBSchemaUpdater dbUpdater = new DBSchemaUpdater();
                                dbUpdater.DoIt();
                            }

                            Mediator.Instance.Register(this);

                            if (!RETIAMMDebug.DEBUG_EARLY_WINDOW)
                                closeResult = StartUI();
                            else
                            {
                                ////Organizer organizerForImport = new Organizer();
                                ////OrganizerRows activityDBForImport = new OrganizerRows();
                                ////BL.Import.ConfigurationXmlImporter importer = BL.Import.XmlImporterFactory.CreateConfigurationXmlImporter(
                                ////                                                @"C:\Dev\RetiNet Trespass\RetiAMMNet\Data Templates\ConfigurationForImport1.1.xml",
                                ////                                                organizerForImport, activityDBForImport);
                                //importer.DoIt();

                                TestEarlyWindow wDeviceTest = new TestEarlyWindow();
                                wDeviceTest.ShowDialog();
                                return;
                            }
                        }
                    }
                }

                try
                {
                    App2App.ProduceOutputIfNeeded();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);

                if (CommandLine != null)
                {
                    try
                    {
                        App2App.Status.SetValues(App2AppStatusValues.FatalError, ex.Message);
                        App2App.ProduceOutputIfNeeded();
                    }
                    catch (Exception exOutput)
                    {
                        TULogger.WriteError(exOutput);
                        //intentionally not rethrown
                    }
                }

                MessageBoxEx.ShowError(ex, ResourcesHelper.FindResourceString("ApplicationError"));
            }
            finally
            {
                try
                {
                    if (closeResult == CloseViewResult.RestartApplication)
                        RestartApplication();
                    else
                        ShutdownApplication();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex, ResourcesHelper.FindResourceString("ApplicationError"));
                }
            }
        }

        private void ApplyCustomStyles()
        {
            System.Windows.Controls.Control.FocusVisualStyleProperty.OverrideMetadata(typeof(System.Windows.Controls.Control), new FrameworkPropertyMetadata { DefaultValue = null });
            System.Windows.Media.Animation.Timeline.DesiredFrameRateProperty.OverrideMetadata(typeof(System.Windows.Media.Animation.Timeline), new FrameworkPropertyMetadata { DefaultValue = 20 });
        }

        private CloseViewResult StartUI()
        {
            CloseViewResult closeResult = CloseViewResult.ExitApplication;

            while (true)
            {
                closeResult = EnsureConfiguration(ConfigurationCheckMode.WebServiceAddress
                                                    | ConfigurationCheckMode.InitialConfiguration, false);
                if (closeResult != CloseViewResult.OK)
                    break;

                closeResult = AuthenticateUser();
                if (closeResult != CloseViewResult.OK)
                    break;

                string culture = !UserContext.Culture.IsNullOrEmpty() ? UserContext.Culture : Settings.Culture;
                CultureHelper.ApplyCulture(culture, IsForInternalTest());

                if (UserContext.IsOnlineLogin)
                {
                    closeResult = EnsureConfiguration(ConfigurationCheckMode.TSMOnlineActivationValidity, true);
                    if (closeResult != CloseViewResult.OK)
                    {
                        if (closeResult != CloseViewResult.ExitApplication)
                            closeResult = CloseViewResult.RestartApplication;

                        break;
                    }

                    if (UserContext.IsOnlineLogin)
                        PerformScheduledSynchronization();
                }

                closeResult = RunUI();

                break;
            }

            return closeResult;
        }

        private CloseViewResult EnsureConfiguration(ConfigurationCheckMode mode, bool withProgress)
        {
            CloseViewResult closeResult = CloseViewResult.ExitApplication;

            ITaskResult<ConfigurationCheckResult> result;

            while (true)
            {
                ConfigurationCheckTask tCheck = new ConfigurationCheckTask(mode);
                if (withProgress)
                    result = ProgressDialog.Execute("Login", tCheck, null);
                else
                    result = tCheck.ExecuteSync();

                if (result.Outcome.Status != ConfigurationCheckStatus.ConfigurationDone)
                {
                    if (MessageBoxEx.ShowQuestion(result.Outcome.ErrorMessage + Environment.NewLine + ResourcesHelper.FindResourceString("MessageAskToContinue"), ResourcesHelper.AppTitle) == MessageBoxResult.Yes)
                    {
                        using (ConfigurationViewModel vmConfiguration = new ConfigurationViewModel())
                        {
                            WindowHelper.ShowDialog<ConfigurationWindow, ConfigurationViewModel>(vmConfiguration);
                            closeResult = vmConfiguration.CloseViewResult;
                        }
                    }
                    else
                        closeResult = CloseViewResult.ExitApplication;

                    if (closeResult != CloseViewResult.OK && closeResult != CloseViewResult.Cancel)
                        break;
                }
                else
                    return CloseViewResult.OK;
            }

            return closeResult;
        }

        private void PerformScheduledSynchronization()
        {
            ConfigurationCheckResult syncResult;

            ConfigurationChecker checker = new ConfigurationChecker();
            syncResult = checker.DoIt(ConfigurationCheckMode.ScheduledSynchronization);

            if (syncResult.Status != ConfigurationCheckStatus.ConfigurationDone)
            {
                SynchronizeWithServerCommand cmdSync = new SynchronizeWithServerCommand(false, () => true);
                cmdSync.Execute();
            }
        }

        private CloseViewResult AuthenticateUser()
        {
            if (!RETIAMMDebug.DEBUG_SKIP_LOGIN)
            {
                if (App2App.IsApplicable)
                {
                    using (IAMMServiceProxy svcAMM = CreateAMMService())
                    {
                        LoginOutcomesExtended loginOutcome = LoginViewModel.PerformLogin(svcAMM, App2App.ParametersData.Idn, App2App.ParametersData.Username, App2App.ParametersData.Password, true).Outcome;
                        if (loginOutcome == LoginOutcomesExtended.Success)
                        {
                            return CloseViewResult.OK;
                        }
                        else
                        {
                            string errorMessage = ResourcesHelper.FindResourceString("LoginOutcomesExtended_" + loginOutcome.ToString());
                            App2App.Status.SetValues(App2AppStatusValues.LoginFailed, errorMessage);
                            return CloseViewResult.ExitApplication;
                        }
                    }
                }
            }
            else
            {
                using (IAMMServiceProxy svcAMM = CreateAMMService())
                {
                    LoginOutcomesExtended loginOutcome = LoginViewModel.PerformLogin(svcAMM, "0AF", "tamm", "1a2s3d4F?", true).Outcome;
                    if (loginOutcome == LoginOutcomesExtended.Success)
                    {
                        return CloseViewResult.OK;
                    }
                }
            }

            using (LoginViewModel vmLogin = new LoginViewModel(null, null))
            {
                WindowHelper.ShowDialog<LoginWindow, LoginViewModel>(vmLogin);
                return vmLogin.CloseViewResult;
            }
        }

        private CloseViewResult RunUI()
        {
            CloseViewResult closeResult = CloseViewResult.ExitApplication;
            BLWorkOrder workOrder = null;

            if (App2App.IsApplicable)
            {
                workOrder = App2App.WorkOrder;
            }

            if (workOrder == null)
            {
                workOrder = BLWorkOrder.Create<BLWorkOrder>(UserContext.IDN, UserContext.KOP, null);
                if (RETIAMMDebug.DEBUG_PRESELECT_MODEL)
                {
                    IEnumerable<IDeviceModel> enabledModels = DeviceModelDB.GetLicensedModels(UserContext.IDN);
                    var debugPreselectedModel = enabledModels.FirstOrDefault(x => x.Name == RETIAMMDebug.DebugPreselectedModel);
                    if (debugPreselectedModel != null)
                        workOrder.Device.Model.GetValuesFrom(debugPreselectedModel);
                }
            }

            using (WorkOrderPerformViewModel vmPerform = new WorkOrderPerformViewModel(workOrder))
            {
                WindowHelper.ShowDialog<WorkOrderPerformWindow, WorkOrderPerformViewModel>(vmPerform);
                closeResult = vmPerform.CloseViewResult;
            }

            return closeResult;
        }

        private bool IsForInternalTest()
        {
            return CommandLine.Arguments[CommandLineArg.InternalTest] == "ON";
        }

        public static IAMMServiceProxy CreateAMMService()
        {
            IAMMServiceProxy svcAMM = new AMMServiceProxy(UserContext, Settings.RETIAMMServiceAddress, Mediator.Instance);
            return svcAMM;
        }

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
            TULogger.WriteInfo("End application v{0}", AssemblyHelper.GetCurrentVersion());
            try
            {
                base.OnExit(e);
                Mediator.Instance.Unregister(this);
                DeviceCommunicator.Instance.Shutdown();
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

        private void RestartApplication()
        {
            try
            {
                ShutdownApplication();
                Process.Start(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RETIAMM.exe"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().FullName, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static IUserContext UserContext { get; private set; }

        public static RETIAMMSettings Settings { get { return RETIAMMSettings.Instance; } }

        public static CommandLineInfo CommandLine { get; protected set; }

        public static App2AppInfo App2App { get; protected set; }

        public static WebServiceStatus WebServiceStatus { get; protected set; }

        [MediatorMessageSink]
        public void OnNotifyWebServiceStatusChanged(WebServiceStatus webServiceStatus)
        {
            Dispatcher.BeginInvoke(new Action(() => { App.WebServiceStatus = webServiceStatus; }));
        }
    }
}
