using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Helpers;
using System.Windows;
using RETIAMM.MVVM.Commands;
using RETIAMM.Commands;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Menu;
using RETIAMM.CustomUI;
using RETIAMM.Comm.Helpers;
using RETIAMM.Common.Observable;
using RETIAMM.Common;
using RETIAMM.BL.IO;
using RETIAMM.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.Events;
using RETIAMM.MVVM.Views;
using RETIAMM.BL.Settings;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;
using System.Windows.Media;
using RETIAMM.Contracts.Apm;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Comm;
using System.IO;
using RETIAMM.CustomUI.OpenFileDialog;
using RETIAMM.Helpers;

namespace RETIAMM.Configuration
{
    public class ConfigurationViewModel : RETIAMMViewModelBase
    {
        public ConfigurationViewModel()
            : base(null, null, validateAfterUILoaded: true)
        {
            try
            {
                Initialize();
                SetupValidations();
                Bind();
                CreateCommands();
                EnsureMenuItems();
                AcceptChanges();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void Initialize()
        {
            TSMActivationKeyValid = new RETIAMMValueInfo<bool>(this, "TSMActivationKeyValid");
            TSMActivationKeyValid.Behavior.ApplyAlways = true;
            TSMActivationKeyValid.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            IOPorts = new KvpStringObservableCollection();
            SelectedIOPort = new RETIAMMValueInfo<KVStringPair>(this, SelectedIOPortPropertyChangeArgs.PropertyName);
            AMMServiceAddress = new RETIAMMValueInfo<string>(this, AMMServiceAddressPropertyChangeArgs.PropertyName);
            AMMServiceAddress.ValueChanged += new EventHandler<EventArgs>(OnWebServiceAddressChanged).MakeWeak(eh => AMMServiceAddress.ValueChanged -= eh);
            ExportPathFileName = new RETIAMMValueInfo<string>(this, "ExportPathFileName");
            ExportPathFileName.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Left);

            HeaderTitle = ResourcesHelper.FindResourceString("Settings");
            HeaderIcon = ResourcesHelper.ImageHeaderConfiguration;
        }

        private void SetupValidations()
        {
            this.AddValidationForMandatorySelection(() => SelectedIOPort)
                 .When(() => SelectedIOPort.Value == null)
                 .UseAsWarning();

            this.AddValidationForFatal(() => AMMServiceAddress)
                 .When(() => !ConfigurationChecker.CheckWebServiceAddress(AMMServiceAddress.Value));

            this.AddValidationFor(() => TSMActivationKeyValid)
                .When(() => true)
                .UseBrokenDescription(() => TSMActivationKeyValid.Value
                                            ? ResourcesHelper.FindResourceString("TSMActivationPresent")
                                            : ResourcesHelper.FindResourceString("TSMActivationMissing"))
                .UseAsWarning()
                .OnBehavior(x =>
                {
                    x.ErrorBackground = TSMActivationKeyValid.Value ? ResourcesHelper.AndroidGreenBrush : ResourcesHelper.DeviceErrorBrush;
                    x.ErrorForeground = new SolidColorBrush(Colors.White);
                    x.ErrorSymbol = TSMActivationKeyValid.Value ? "" : "!";
                });

            this.AddValidationForFatal(() => ExportPathFileName)
                .When(() => ExportPathFileName.Value.With(x => x.Length) > 255);
        }

        private void LoadAndBindIOPorts()
        {
            KVStringPair previousSelectedIOPort = SelectedIOPort.Value;

            string title = ClientResources.GetResourceString("EnumeratingCommPorts");

            var enumerateSerialPortsTask = new EnumerateSerialPortsTask();
            ITaskResult<List<ISerialPortInfo>> enumerateSerialPortsTaskResult = null;
            Action doWork = () => enumerateSerialPortsTaskResult = enumerateSerialPortsTask.ExecuteSync();
            WaitTask tWait = new WaitTask(doWork, null, 500, title, "CONFIGURATION");

            var tskSerialPortResult = ProgressDialog.Execute(ResourcesHelper.AppTitle, tWait);

            if (tskSerialPortResult.Exception == null)
            {
                AppDispatcher.Invoke(new Action(() =>
                {
                    try
                    {
                        var serialPortOutcomes = enumerateSerialPortsTaskResult.Outcome;

                        IEnumerable<KVStringPair> ioPorts = serialPortOutcomes
                        .Select(x => new KVStringPair(x.DeviceID, x.Description));

                        IOPorts.ClearAndAddRange(ioPorts);

                        SelectedIOPort.SetValue(IOPorts.FirstOrDefault(x => x.Key == previousSelectedIOPort.With(y => y.Key)));
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError(ex);
                        //intentionally not rethrown
                    }
                }));
            }
        }

        protected override void Bind()
        {
            base.Bind();

            BindTsmStuff();
            AMMServiceAddress.SetValue(App.Settings.RETIAMMServiceAddress ?? null);
            LoadAndBindIOPorts();
            SelectedIOPort.SetValue(IOPorts.FirstOrDefault(x => x.Key == (App.Settings.OpticalProbePort ?? null)));
            ExportPathFileName.SetValue(App.Settings.ExportPath);
            IOPortRefreshRequested = false;

            Validate();
        }

        private void BindTsmStuff()
        {
            DeviceID = TSMActivationHelper.GetNodeID().ToHexString();

            bool isTsmLibraryActive = new ConfigurationChecker()
                                         .DoIt(ConfigurationCheckMode.TSMActivationValidity)
                                         .Status == ConfigurationCheckStatus.ConfigurationDone;
            TSMActivationKeyValid.SetValue(isTsmLibraryActive);
        }

        private void RevokeTSMActivation()
        {
            try
            {
                MessageBoxResult result = MessageBoxEx.ShowQuestion(ResourcesHelper.FindResourceString("MessageAskContinueWithRevokingTSMActivation"), this.HeaderTitle);
                if (result == MessageBoxResult.Yes)
                {
                    using (IAMMServiceProxy svcAMM = App.CreateAMMService())
                    {
                        var revokeOutcome = svcAMM.RevokeTSMLibrary();
                        if (revokeOutcome.Outcome != DataOutcomes.Success)
                        {
                            MessageBoxEx.ShowError(ResourcesHelper.FindResourceString("UnableToRevokeTSMLicence"));
                        }
                        else
                        {
                            TSMActivationHelper.DeleteActivation();
                            RaiseCloseRequest(CloseViewResult.RestartApplication);
                            Mediator.Instance.NotifyColleagues(App.MessageCloseView, CloseViewResult.RestartApplication);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void AskUserForExportPath()
        {
            try
            {
                string exportPathFolder = GuiHelper.BrowseForFolder();
                if (!exportPathFolder.IsNullOrEmpty())
                    ExportPathFileName.SetValue(exportPathFolder);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RETIAMMValueInfo<bool> TSMActivationKeyValid { get; protected set; }

        private void SaveConfiguration()
        {
            try
            {
                IValueInfoValidationStatus validationStatus = Validate();
                if (validationStatus.IsValid)
                {
                    bool ammServiceAddressWasChanged = AMMServiceAddressChanged;

                    App.Settings.RETIAMMServiceAddress = AMMServiceAddress.Value;

                    if (ammServiceAddressWasChanged)
                        App.Settings.SaveLastUpdateInfoAziendaDateTime(DateTime.MinValue);

                    App.Settings.OpticalProbePort = SelectedIOPort.Value.With(x => x.Key);

                    if (Directory.Exists(ExportPathFileName.Value))
                        App.Settings.ExportPath = ExportPathFileName.Value;

                    App.Settings.Save();
                    OnPropertyChanged(null);
                    AcceptChanges();

                    bool closeRequested;

                    ConfigurationChecker checker = new ConfigurationChecker();
                    closeRequested = checker.DoIt(ConfigurationCheckMode.WebServiceAddress
                                                    | ConfigurationCheckMode.InitialConfiguration
                                                    | ConfigurationCheckMode.TSMActivationValidity)
                                                   .Status == ConfigurationCheckStatus.ConfigurationDone
                                                   && !ammServiceAddressWasChanged;

                    MessageBoxEx.ShowInformation(ResourcesHelper.FindResourceString("MessageSavingSuccess"));

                    if (closeRequested)
                        RaiseCloseRequest(CloseViewResult.OK);

                    NotifyConfigurationChanged();
                }
                else
                {
                    RaiseScrollToFirstElementInError();
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void OnSinchronizationComplete()
        {
            try
            {
                OnTSMLibraryChanged();
                NotifyConfigurationChanged();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private bool AMMServiceAddressChanged { get { return App.Settings.RETIAMMServiceAddress != AMMServiceAddress.Value; } }

        private void OnWebServiceAddressChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                try
                {
                    OnPropertyChanged(null);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }

        private void OnTSMLibraryChanged()
        {
            try
            {
                BindTsmStuff();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void NotifyConfigurationChanged()
        {
            Mediator.Instance.NotifyColleagues(App.MessageConfigurationChanged, true);
        }

        public bool CanSynchronizeWithServer
        {
            get
            {
                return !AMMServiceAddress.Value.IsNullOrWhiteSpace()
                    && !AMMServiceAddressChanged
                    && GetLastValidationResults() != ValueInfoValidationResults.Critical;
            }
        }

        public KvpStringObservableCollection IOPorts { get; set; }

        private static readonly ValueInfoPropertyChangedEventArgs SelectedIOPortPropertyChangeArgs = ValueInfoPropertyChangedEventArgs.Create<ConfigurationViewModel>(x => x.SelectedIOPort);
        public RETIAMMValueInfo<KVStringPair> SelectedIOPort { get; protected set; }

        private readonly static ValueInfoPropertyChangedEventArgs AMMServiceAddressPropertyChangeArgs = ValueInfoPropertyChangedEventArgs.Create<ConfigurationViewModel>(x => x.AMMServiceAddress);
        public RETIAMMValueInfo<string> AMMServiceAddress { get; protected set; }

        public RETIAMMValueInfo<string> ExportPathFileName { get; protected set; }

        private string _deviceID;
        public string DeviceID
        {
            get { return _deviceID; }
            set
            {
                _deviceID = value;
                OnPropertyChanged(() => DeviceID);
            }
        }

        private bool _ioPortRefreshRequested;
        public bool IOPortRefreshRequested
        {
            get { return _ioPortRefreshRequested; }
            set
            {
                _ioPortRefreshRequested = value;

                if (value)
                    try
                    {
                        LoadAndBindIOPorts();
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError(ex);
                        MessageBoxEx.ShowError(ex);
                    }

                OnPropertyChanged(() => IOPortRefreshRequested);
            }
        }

        public RelayCommand ExportPathFileNamePickerCommand { get; protected set; }
        public SynchronizeWithServerCommand SynchronizeWithServerCommand { get; private set; }
        public TSMActivationCommand TSMActivationCommand { get; private set; }
        public RelayCommand RevokeTSMActivationCommand { get; private set; }
        public RelayCommand SaveConfigurationCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SynchronizeWithServerCommand = new SynchronizeWithServerCommand(true, outcome => OnSinchronizationComplete(), () => CanSynchronizeWithServer);
            TSMActivationCommand = new TSMActivationCommand(() => !TSMActivationHelper.IsTSMActivated(), args => OnTSMLibraryChanged());
            RevokeTSMActivationCommand = new RelayCommand(() => RevokeTSMActivation(), () => TSMActivationKeyValid.Value);
            ExportPathFileNamePickerCommand = new RelayCommand(() => AskUserForExportPath());
            SaveConfigurationCommand = new RelayCommand(() => SaveConfiguration());
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();
            return childMenuItems;
        }
    }
}