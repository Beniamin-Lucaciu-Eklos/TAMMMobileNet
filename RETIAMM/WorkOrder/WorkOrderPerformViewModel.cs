using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Common.Extensions;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Menu;
using RETIAMM.Commands;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Observable;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.MVVM.Views;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using System.Globalization;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Device.Views.Meter;
using RETIAMM.Device.ViewModels.Meter;
using RETIAMM.Device.ViewModels.Gateway;
using RETIAMM.Device.ViewModels.Datalogger;
using RETIAMM.Device.Views.Gateway;
using RETIAMM.Device.Views.Datalogger;
using RETIAMM.MVVM.Helpers;
using System.Windows.Controls;
using RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings;
using RETIAMM.Device.Views.Enigma.DroneKompact;
using RETIAMM.Contracts;
using RETIAMM.Device.ViewModels.Enigma;
using RETIAMM.Device.Views.Enigma;
using System.Windows.Threading;
using RETIAMM.Device;
using RETIAMM.Device.ViewModels;

namespace RETIAMM.WorkOrder
{
    public class WorkOrderPerformViewModel : DeviceBaseViewModel
    {
        public WorkOrderPerformViewModel(BLWorkOrder workOrder)
            : base(null, workOrder, validateAfterUILoaded: false)
        {
            Initialize();
            Bind();
            CreateCommands();
            EnsureMenuItems();
            ChangeContent(WorkOrderPerformContentType.SupperView);
            AcceptChanges();
        }

        protected override void Initialize()
        {
            Activities = new ObservableCollectionEx<IDeviceActivity>();

            DeviceConnector = new DeviceConnectorViewModel(this, DeviceIdentifierArgs.PropertyName);
            DeviceConnector.Changed += OnDeviceConnectorChanged;

            PendingActivityInfo = new PendingActivityInProgressInfoViewModel();
            ActivityWarning = new ActivityWarningViewModel();

            HeaderTitle = ResourcesHelper.FindResourceString("DeviceManagement");
            IsDeviceMenuVisible = false;

            Version = ResourcesHelper.AppVersionDescription;
        }

        protected override void Bind()
        {
            base.Bind();

            WorkOrder.MoveToProcessingIfNeeded(false);

            CompletedActivitiesPercentageFormatted = string.Format("{0}%", WorkOrder.CompletedActivitiesPercentage());

            BindActivities();

            Validate();
        }

        private void BindActivities()
        {
            Activities.ClearAndAddRange(WorkOrder.Activities);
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

        protected virtual void OnDeviceConnectorChanged(DeviceIdentifyEventArgs eIdentify)
        {
            try
            {
                WorkOrderPerformContentType contentToShow = WorkOrderPerformContentType.SupperView;

                if (WorkOrder.Device.CommSessionData.IsIdentified && WorkOrder.Device.CommSessionData.IsConnected)
                {
                    if (CurrentContentType != WorkOrderPerformContentType.SupperView)
                        contentToShow = CurrentContentType;
                    else
                        contentToShow = WorkOrderPerformContentType.DeviceMain;
                }
                else
                {
                    contentToShow = WorkOrderPerformContentType.SupperView;
                }

                if (contentToShow == WorkOrderPerformContentType.SupperView)
                    HideActivityWarning();

                if (eIdentify.Reason != DeviceConnectorChangeReason.DeviceRefreshed
                    && eIdentify.Reason != DeviceConnectorChangeReason.DeviceWritten)
                {
                    PendingActivityInfo.StopCountdown();
                    _contents.ClearViewStates();
                }

                ChangeContent(contentToShow);

                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        [MediatorMessageSink(App.MessageDeviceRefreshContent)]
        public void OnNotifyDeviceRefreshContentRequest(bool isCommand)
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    DeviceActivityBaseViewModel vmActivity = CurrentContentViewModel as DeviceActivityBaseViewModel;
                    SequenceModelParam smpRead = vmActivity != null
                                                 ? vmActivity.SequenceModelParamForReading()
                                                 : SequenceModelParam.SEQUENCE_DEFAULT;
                    DeviceConnector.IdentifyDevice(IdentifyReason.Refresh, smpRead);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        public ProceedResult Proceed(IDeviceActivityPerformer performer)
        {
            return DeviceConnector.ProceedCore(performer);
        }

        [MediatorMessageSink(App.MessagePendingActivityStartCountdown)]
        public void OnStartCountdown(PendingActivityProgressParams @params)
        {
            DispatcherPriority priorityWaitForEvents = DispatcherPriority.ApplicationIdle;
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    PendingActivityInfo.StartCountdown(@params);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }), priorityWaitForEvents);

        }

        [MediatorMessageSink(App.MessagePendingActivityStopCountdown)]
        public void OnStopCountdown(bool dummy)
        {
            DispatcherPriority priorityWaitForEvents = DispatcherPriority.ApplicationIdle;
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    PendingActivityInfo.StopCountdown();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }), priorityWaitForEvents);
        }

        public void ShowActivityWarning(string description)
        {
            DispatcherPriority priorityWaitForEvents = DispatcherPriority.ApplicationIdle;
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    ActivityWarning.Description.Value = description;
                    ActivityWarning.IsActive.Value = true;
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }), priorityWaitForEvents);

        }

        public void HideActivityWarning()
        {
            DispatcherPriority priorityWaitForEvents = DispatcherPriority.ApplicationIdle;
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    ActivityWarning.IsActive.Value = false;
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }), priorityWaitForEvents);
        }

        //protected virtual bool RefreshDeviceUnreadContent(bool notifyColleaguesAlso)
        //{
        //    bool wasRefreshed = false;

        //    try
        //    {
        //        BLDeviceActivity activityForReading = ActivityForReading();
        //        BLDeviceActivity activityForReadingUnreadContent = WorkOrder.CreateFakeActivity(activityForReading.DB.CAU, activityForReading.Sequence.Select(x => x.OperationType));
        //        WorkOrder.Device.RemoveOperationsByAlreadyReadValues(activityForReadingUnreadContent.Sequence);

        //        wasRefreshed = ReadDeviceContentOnly(activityForReadingUnreadContent, checkIdentityAlso, false);
        //        if (wasRefreshed)
        //        {
        //            activityForReading.Sequence.JoinResults(activityForReadingUnreadContent.Sequence);
        //            if (!activityForReading.IsFake && !App.IsSmartMode)
        //            {
        //                activityForReading.SaveAll();
        //            }

        //            if (notifyColleaguesAlso)
        //                Mediator.Instance.NotifyColleagues(App.MessageDeviceContentChanged,false);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TULogger.WriteError(ex);
        //        MessageBoxEx.ShowError(ex);
        //    }

        //    return wasRefreshed;
        //}

        private void CompleteWorkOrder()
        {
            try
            {
                if (!WorkOrder.CanComplete())
                    throw new InvalidOperationException(ResourcesHelper.FindResourceString("CannotCompleteWorkOrder"));

                WorkOrder.MoveToComplete(false);

                RaiseCloseRequest(CloseViewResult.OK);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public static readonly ValueInfoPropertyChangedEventArgs DeviceIdentifierArgs = ValueInfoPropertyChangedEventArgs.Create<WorkOrderPerformViewModel>(x => x.DeviceConnector);
        public DeviceConnectorViewModel DeviceConnector { get; protected set; }

        private bool _isDeviceMenuVisible;
        public bool IsDeviceMenuVisible
        {
            get { return _isDeviceMenuVisible; }
            set { _isDeviceMenuVisible = value; OnPropertyChanged(() => IsDeviceMenuVisible); }
        }

        public ObservableCollectionEx<IDeviceActivity> Activities { get; private set; }

        private WorkOrderPerformContentType _currentContentType;
        public WorkOrderPerformContentType CurrentContentType
        {
            get
            {
                return _currentContentType;
            }
            set
            {
                if (_currentContentType != value)
                {
                    _currentContentType = value;
                    OnPropertyChanged(() => CurrentContentType);
                }
            }
        }

        private UserControl _currentContent;
        public UserControl CurrentContent
        {
            get
            {
                return _currentContent;
            }
            set
            {
                if (_currentContent != value)
                {
                    _currentContent = value;
                    OnPropertyChanged(() => CurrentContent);
                }
            }
        }

        private RETIAMMViewModelBase _currentContentViewModel;
        public RETIAMMViewModelBase CurrentContentViewModel
        {
            get
            {
                return _currentContentViewModel;
            }
            set
            {
                if (_currentContentViewModel != value)
                {
                    _currentContentViewModel = value;
                    OnPropertyChanged(() => CurrentContentViewModel);
                }
            }
        }

        private bool CloseCurrentContent()
        {
            CloseViewRequestEventArgs eClose = new CloseViewRequestEventArgs(CloseViewResult.Cancel);

            RETIAMMViewModelBase contentDataContext = CurrentContent.With(x => x.DataContext as RETIAMMViewModelBase);
            if (contentDataContext != null)
            {
                contentDataContext.OnViewCloseRequest(eClose);
                if (!eClose.Cancel)
                    contentDataContext.Dispose();
            }

            return !eClose.Cancel;
        }

        private MenuItemViewModel _lastSelectedNavigationMenuItem;
        private MenuItemViewModel _selectedNavigationMenuItem;
        public MenuItemViewModel SelectedNavigationMenuItem
        {
            get { return _selectedNavigationMenuItem; }
            set
            {
                if (value != null && _selectedNavigationMenuItem != value)
                {
                    _lastSelectedNavigationMenuItem = _selectedNavigationMenuItem;
                    _selectedNavigationMenuItem = value;
                    OnPropertyChanged(() => SelectedNavigationMenuItem);
                }
            }
        }

        private string _version;
        public string Version
        {
            get { return _version; }
            set { _version = value; OnPropertyChanged(() => Version); }
        }

        private string _completedActivitiesPercentageFormatted;
        public string CompletedActivitiesPercentageFormatted
        {
            get { return _completedActivitiesPercentageFormatted; }
            set { _completedActivitiesPercentageFormatted = value; OnPropertyChanged(() => CompletedActivitiesPercentageFormatted); }
        }

        private void AssignView(RETIAMMViewModelBase content, UserControl view, MenuItemViewModel mnuNavigation)
        {
            view.DataContext = content;
            CurrentContent = view;
            CurrentContentViewModel = content;
            SelectedNavigationMenuItem = mnuNavigation;

            bool anyMenuEnabled = false;
            foreach (WorkOrderPerformContentType contentType in Enum.GetValues(typeof(WorkOrderPerformContentType)))
            {
                if (_contents.ContainsKey(contentType))
                {
                    bool canView = CanViewContent(contentType);
                    anyMenuEnabled |= canView;
                    _contents[contentType].MenuItem.IsEnabled = canView;
                    _contents[contentType].MenuItem.MenuVisibility = canView ? Visibility.Visible : Visibility.Collapsed;
                    RearrangeMenuItemTitle(contentType);
                }
            }

            IsDeviceMenuVisible = anyMenuEnabled;
        }

        private void RearrangeMenuItemTitle(WorkOrderPerformContentType contentType)
        {
            switch (contentType)
            {
                case WorkOrderPerformContentType.ValveConfiguration:
                    switch (Device.Model.Service)
                    {
                        case DeviceService.Electric:
                            _contents[contentType].MenuItem.MenuTitle = ResourcesHelper.FindResourceString("ConfigureSupply");
                            break;
                        default:
                            _contents[contentType].MenuItem.MenuTitle = ResourcesHelper.FindResourceString("ConfigureValve");
                            break;
                    }
                    break;

                default:
                    break;
            }
        }

        private T CreateOrRecoverPendingActivityViewModel<T>() where T : IPendingCapable
        {
            if (PendingActivityInfo.ActivityViewModel != null
                && PendingActivityInfo.ActivityViewModel.GetType() == typeof(T))
            {
                return (T)PendingActivityInfo.ActivityViewModel;
            }
            else
            {
                T vm = (T)Activator.CreateInstance(typeof(T), this);
                return vm;
            }
        }

        private bool _changingContent;
        private void ChangeContent(WorkOrderPerformContentType contentType)
        {
            if (_changingContent)
                return;

            if (!CanViewContent(contentType))
                return;

            if (!CloseCurrentContent())
            {
                if (CurrentContentType != contentType)
                {
                    _changingContent = true;
                    try
                    {
                        SelectedNavigationMenuItem = _lastSelectedNavigationMenuItem;
                    }
                    finally
                    {
                        _changingContent = false;
                    }
                }

                return;
            }

            _changingContent = true;
            try
            {
                CurrentContentType = contentType;

                switch (CurrentContentType)
                {
                    case WorkOrderPerformContentType.DeviceMain:
                        if (WorkOrder.Organizer.Model.Name == DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT)
                        {
                            AssignView(new DeviceMainForDroneKompactViewModel(this), new DeviceMainForDroneKompactView(), _contents[WorkOrderPerformContentType.DeviceMain].MenuItem);
                        }
                        else
                        {
                            switch (WorkOrder.Organizer.Model.ModelType)
                            {
                                case ModelType.Gateway:
                                    AssignView(new DeviceMainForGatewayViewModel(this), new DeviceMainForGatewayView(), _contents[WorkOrderPerformContentType.DeviceMain].MenuItem);
                                    break;

                                case ModelType.DataLogger:
                                    AssignView(new DeviceMainForDataloggerViewModel(this), new DeviceMainForDataloggerView(), _contents[WorkOrderPerformContentType.DeviceMain].MenuItem);
                                    break;
                                default:
                                    AssignView(new DeviceMainForMeterViewModel(this), new DeviceMainForMeterView(), _contents[WorkOrderPerformContentType.DeviceMain].MenuItem);
                                    break;
                            }
                        }
                        break;

                    case WorkOrderPerformContentType.Installation:
                        if (WorkOrder.Organizer.Model.Name == DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT
                            || WorkOrder.Organizer.Model.Name == DeviceModelNames.TECNOSYSTEM_NEXT)
                        {
                            AssignView(new InstallationForEnigmaViewModel(this), new NewInstallationForDroneKompactView(), _contents[WorkOrderPerformContentType.Installation].MenuItem);
                        }
                        else
                        {
                            switch (WorkOrder.Organizer.Model.ModelType)
                            {
                                case ModelType.Gateway:
                                    AssignView(new NewInstallationForGatewayViewModel(this), new NewInstallationForGatewayView(), _contents[WorkOrderPerformContentType.Installation].MenuItem);
                                    break;

                                case ModelType.DataLogger:
                                    AssignView(new NewInstallationForDataloggerViewModel(this), new NewInstallationForDataloggerView(), _contents[WorkOrderPerformContentType.Installation].MenuItem);
                                    break;
                                default:
                                    if (WorkOrder.Organizer.Model.CommProfile.Value == CommunicationProfile.NBIoT && WorkOrder.Organizer.Model.Service == DeviceService.Gas)
                                    {
                                        AssignView(new NewInstallationForNBioTMeterViewModel(this), new NewInstallationForMeterView(), _contents[WorkOrderPerformContentType.Installation].MenuItem);
                                    }
                                    else
                                    {
                                        AssignView(new NewInstallationForMeterViewModel(this), new NewInstallationForMeterView(), _contents[WorkOrderPerformContentType.Installation].MenuItem);
                                    }
                                    break;
                            }
                        }
                        break;

                    case WorkOrderPerformContentType.ResetCurrentDiagnostics:
                        AssignView(new DiagnosticsResetForMeterViewModel(this), new DiagnosticsResetForMeterView(), _contents[WorkOrderPerformContentType.ResetCurrentDiagnostics].MenuItem);
                        break;

                    case WorkOrderPerformContentType.CommunicationManagement:
                        switch (WorkOrder.Organizer.Model.ModelType)
                        {
                            case ModelType.Gateway:
                                AssignView(new CommunicationManagementForGatewayViewModel(this), new CommunicationManagementForGatewayView(), _contents[WorkOrderPerformContentType.CommunicationManagement].MenuItem);
                                break;

                            case ModelType.DataLogger:
                                AssignView(new CommunicationManagementForDataloggerViewModel(this), new CommunicationManagementForDataloggerView(), _contents[WorkOrderPerformContentType.CommunicationManagement].MenuItem);
                                break;

                            default:
                                if (WorkOrder.Organizer.Model.CommProfile.Value == CommunicationProfile.NBIoT && WorkOrder.Organizer.Model.Service == DeviceService.Gas)
                                {
                                    AssignView(new CommunicationManagementForNBioTMeterViewModel(this), new CommunicationManagementForMeterView(), _contents[WorkOrderPerformContentType.CommunicationManagement].MenuItem);
                                }
                                else
                                {
                                    AssignView(new CommunicationManagementForMeterViewModel(this), new CommunicationManagementForMeterView(), _contents[WorkOrderPerformContentType.CommunicationManagement].MenuItem);
                                }
                                break;
                        }
                        break;

                    case WorkOrderPerformContentType.ValveConfiguration:
                        switch (WorkOrder.Organizer.Model.ModelType)
                        {
                            default:
                                AssignView(new ValveConfigurationForMeterViewModel(this), new ValveConfigurationForMeterView(), _contents[WorkOrderPerformContentType.ValveConfiguration].MenuItem);
                                break;
                        }

                        break;

                    case WorkOrderPerformContentType.FirmwareUpdate:
                        if (WorkOrder.Organizer.Model.Name == DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT)
                        {
                            AssignView(new FirmwareUpdateForDroneKompactViewModel(this), new FirmwareUpdateForDroneKompactView(), _contents[WorkOrderPerformContentType.FirmwareUpdate].MenuItem);
                        }
                        else
                        {
                            switch (WorkOrder.Organizer.Model.ModelType)
                            {
                                case ModelType.DataLogger:
                                    AssignView(new FirmwareUpdateForDataloggerViewModel(this, null), new FirmwareUpdateForDataloggerView(), _contents[WorkOrderPerformContentType.FirmwareUpdate].MenuItem);
                                    break;
                                case ModelType.Gateway:
                                    AssignView(new FirmwareUpdateForGatewayViewModel(this), new FirmwareUpdateForGatewayView(), _contents[WorkOrderPerformContentType.FirmwareUpdate].MenuItem);
                                    break;
                                default:
                                    AssignView(new FirmwareUpdateForMeterViewModel(this), new FirmwareUpdateForMeterView(), _contents[WorkOrderPerformContentType.FirmwareUpdate].MenuItem);
                                    break;
                            }
                        }
                        break;

                    case WorkOrderPerformContentType.DataReadings:
                        switch (WorkOrder.Device.Model.ModelType)
                        {
                            case ModelType.Gateway:
                                AssignView(new DataReadingsMainForGatewayViewModel(this), new DataReadingsMainForGatewayView(), _contents[WorkOrderPerformContentType.DataReadings].MenuItem);
                                break;

                            case ModelType.DataLogger:
                                AssignView(new DataReadingsMainForDataloggerViewModel(this), new DataReadingsMainForDataloggerView(), _contents[WorkOrderPerformContentType.DataReadings].MenuItem);
                                break;

                            default:
                                AssignView(new DataReadingsMainForMeterViewModel(this), new DataReadingsMainForMeterView(), _contents[WorkOrderPerformContentType.DataReadings].MenuItem);
                                break;
                        }
                        break;

                    case WorkOrderPerformContentType.AdvancedSettings:
                        if (WorkOrder.Organizer.Model.Name == DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT)
                        {
                            AssignView(new AdvancedSettingsForDroneKompactViewModel(this), new AdvancedSettingsForDroneKompactView(), _contents[WorkOrderPerformContentType.AdvancedSettings].MenuItem);
                        }
                        else
                        {
                            switch (WorkOrder.Device.Model.ModelType)
                            {
                                case ModelType.DataLogger:
                                    AssignView(new AdvancedSettingsForDataloggerViewModel(this), new AdvancedSettingsForDataloggerView(), _contents[WorkOrderPerformContentType.AdvancedSettings].MenuItem);
                                    break;

                                case ModelType.Gateway:
                                    AssignView(new AdvancedSettingsForGatewayViewModel(this), new AdvancedSettingsForGatewayView(), _contents[WorkOrderPerformContentType.AdvancedSettings].MenuItem);
                                    break;

                                case ModelType.GdM:
                                    AssignView(new AdvancedSettingsForMeterViewModel(this), new AdvancedSettingsForMeterView(), _contents[WorkOrderPerformContentType.AdvancedSettings].MenuItem);
                                    break;
                            }
                        }
                        break;

                    case WorkOrderPerformContentType.BatteryChange:
                        switch (WorkOrder.Device.Model.ModelType)
                        {
                            case ModelType.GdM:
                                RETIAMMViewModelBase vmForBatteries;

                                if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_HM))
                                {
                                    vmForBatteries = new BatteryChangeForFiorentiniHMViewModel(this);
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_SICONIA_NBIOT))
                                {
                                    vmForBatteries = new BatteryChangeForSiconiaNBIoTViewModel(this);
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_PLUS))
                                {
                                    vmForBatteries = new BatteryChangeForMeterSimpleViewModel(this);
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_MINI))
                                {
                                    vmForBatteries = new BatteryChangeForFiorentiniExplorerMiniViewModel(this);
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_DLMS_UNITS))
                                {
                                    vmForBatteries = CreateOrRecoverPendingActivityViewModel<BatteryChangeForDLMSUniTSViewModel>();
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_SAMGAS_DLMS_UNITS))
                                {
                                    vmForBatteries = CreateOrRecoverPendingActivityViewModel<BatteryChangeForSamgasDLMSUniTSViewModel>();
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_GALLUS))
                                {
                                    vmForBatteries = CreateOrRecoverPendingActivityViewModel<BatteryChangeForItronGallusViewModel>();
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_ITRON_RF1_sVG_DLMS))
                                {
                                    vmForBatteries = new BatteryChangeForItronRF1sVGViewModel(this);
                                }
                                else if (WorkOrder.Device.Model.Supports(UIModelParam.BATTERY_CHANGE_METERITALIA_ECOR4))
                                {
                                    vmForBatteries = new BatteryChangeForMeterItaliaEcor4ViewModel(this);
                                }
                                else
                                {
                                    vmForBatteries = new BatteryChangeForMeterViewModel(this);
                                }

                                AssignView(vmForBatteries, new BatteryChangeForMeterView(), _contents[WorkOrderPerformContentType.BatteryChange].MenuItem);

                                break;

                            case ModelType.DataLogger:
                                AssignView(new BatteryChangeForDataloggerViewModel(this), new BatteryChangeForDataloggerView(), _contents[WorkOrderPerformContentType.BatteryChange].MenuItem);
                                break;
                        }
                        break;

                    case WorkOrderPerformContentType.CloneConfiguration:
                        switch (WorkOrder.Device.Model.ModelType)
                        {
                            case ModelType.DataLogger:
                                AssignView(new CloneConfigurationForDataloggerViewModel(this), new CloneConfigurationForDataloggerView(), _contents[WorkOrderPerformContentType.CloneConfiguration].MenuItem);
                                break;

                            case ModelType.Gateway:
                                AssignView(new CloneConfigurationForGatewayViewModel(this), new CloneConfigurationForGatewayView(), _contents[WorkOrderPerformContentType.CloneConfiguration].MenuItem);
                                break;

                            case ModelType.GdM:
                                AssignView(new CloneConfigurationForMeterViewModel(this), new CloneConfigurationForMeterView(), _contents[WorkOrderPerformContentType.CloneConfiguration].MenuItem);
                                break;
                        }
                        break;


                    case WorkOrderPerformContentType.CrossCall:
                        switch (WorkOrder.Device.Model.ModelType)
                        {
                            case ModelType.GdM:
                                AssignView(new CrossCallForMeterViewModel(this), new CrossCallForMeterView(), _contents[WorkOrderPerformContentType.CrossCall].MenuItem);
                                break;
                        }
                        break;

                    case WorkOrderPerformContentType.VolumesAlignment:
                        switch (WorkOrder.Device.Model.ModelType)
                        {
                            case ModelType.DataLogger:
                                AssignView(new MiniEVCDVolumesAlignmentViewModel(this), new VolumesAlignmentForDataloggerView(), _contents[WorkOrderPerformContentType.VolumesAlignment].MenuItem);
                                break;

                            case ModelType.GdM:
                                AssignView(new VolumesAlignmentForMeterViewModel(this), new VolumesAlignmentForMeterView(), _contents[WorkOrderPerformContentType.VolumesAlignment].MenuItem);
                                break;
                        }
                        break;

                    case WorkOrderPerformContentType.WorkOrderDetails:
                        AssignView(CreateAndSubscribeWorkorderDetailsContent(), new WorkOrdeDetailUserControl(), _contents[WorkOrderPerformContentType.WorkOrderDetails].MenuItem);
                        break;

                    case WorkOrderPerformContentType.RealTime:
                        if (WorkOrder.Organizer.Model.Name == DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT
                            || WorkOrder.Organizer.Model.Name == DeviceModelNames.TECNOSYSTEM_NEXT)
                        {
                            AssignView(new RealTimeForEnigmaViewModel(this, _contents[WorkOrderPerformContentType.RealTime].ViewState),
                                        new RealTimeForEnigmaView(), _contents[WorkOrderPerformContentType.RealTime].MenuItem);
                        }
                        break;

                    default:
                        CurrentContentType = WorkOrderPerformContentType.SupperView;
                        AssignView(null, new SupperView(), null);
                        break;
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
            finally
            {
                _changingContent = false;
            }
        }

        private WorkOrderDetailsViewModel CreateAndSubscribeWorkorderDetailsContent()
        {
            WorkOrderDetailsViewModel vmdetails = new WorkOrderDetailsViewModel(this, null, WorkOrder);
            vmdetails.CloseRequest += ((EventHandler<CloseViewRequestEventArgs>)((s, e) =>
            {
                try
                {
                    RaiseCloseRequest(CloseViewResult.ExitApplication);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }

            })).MakeWeak(eh => vmdetails.CloseRequest -= eh);

            return vmdetails;
        }

        private bool CanViewContent(WorkOrderPerformContentType contentType)
        {
            bool canView = false;

            switch (contentType)
            {
                case WorkOrderPerformContentType.SupperView:
                    canView = true;
                    break;

                default:
                    if (WorkOrder.Device.CommSessionData.IsIdentified)
                    {
                        switch (contentType)
                        {
                            case WorkOrderPerformContentType.DeviceMain:
                                canView = true;
                                break;

                            case WorkOrderPerformContentType.Installation:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.Installation);
                                break;

                            case WorkOrderPerformContentType.ValveConfiguration:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.ValveConfiguration);
                                break;

                            case WorkOrderPerformContentType.ResetCurrentDiagnostics:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.ResetCurrentDiagnostics);
                                break;

                            case WorkOrderPerformContentType.CommunicationManagement:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.CommunicationManagement);
                                break;

                            case WorkOrderPerformContentType.FirmwareUpdate:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.FirmwareUpdate);
                                break;

                            case WorkOrderPerformContentType.DataReadings:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.DataReadings);
                                break;

                            case WorkOrderPerformContentType.AdvancedSettings:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.AdvancedSettings);
                                break;

                            case WorkOrderPerformContentType.BatteryChange:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.BatteryChange);
                                break;

                            case WorkOrderPerformContentType.CloneConfiguration:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.CloneConfiguration);
                                break;

                            case WorkOrderPerformContentType.CrossCall:
                                if (!RETIAMMDebug.DEBUG_FORCE_CROSS_CALL)
                                    canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.CrossCall);
                                else
                                    canView = true;
                                break;

                            case WorkOrderPerformContentType.VolumesAlignment:
                                canView = this.WorkOrder.CanExecuteActivity(DeviceActivityCauses.VolumesAlignment);
                                break;

                            case WorkOrderPerformContentType.WorkOrderDetails:
                                canView = App.App2App.IsApplicable;
                                break;

                            case WorkOrderPerformContentType.RealTime:
                                canView = WorkOrder.CanExecuteActivity(DeviceActivityCauses.RealTime);
                                break;

                            default:
                                canView = false;
                                break;
                        }
                    }
                    break;
            }

            return canView;
        }

        public PendingActivityInProgressInfoViewModel PendingActivityInfo { get; private set; }

        public ActivityWarningViewModel ActivityWarning { get; private set; }

        public RelayCommand CompleteCommand { get; private set; }

        public RelayCommand ActivityPerformByLinkCommand { get; private set; }

        public ConfigurationViewCommand ConfigurationViewCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CompleteCommand = new RelayCommand(() => CompleteWorkOrder(), () => WorkOrder.CanComplete());
            ActivityPerformByLinkCommand = new RelayCommand(param => ActivityPerformByLink((DeviceActivityCauses)param));
            ConfigurationViewCommand = new ConfigurationViewCommand(() => true);
        }

        private object ActivityPerformByLink(DeviceActivityCauses selectedDeviceActivityCause)
        {
            DeviceActivityCauses activityToStart = selectedDeviceActivityCause;

            //Casi speciali (attività in Cmb Bar)
            if (IsCommandBarDeviceActivityCauses(activityToStart))
            {
                if (activityToStart == DeviceActivityCauses.BatteryChangeReset)
                    activityToStart = DeviceActivityCauses.BatteryChange;
                else if (activityToStart == DeviceActivityCauses.CommunicationTest)
                    activityToStart = CanViewContent(WorkOrderPerformContentType.CommunicationManagement) ? DeviceActivityCauses.CommunicationManagement : DeviceActivityCauses.Installation;
                else if (activityToStart == DeviceActivityCauses.PM1Affiliation || activityToStart == DeviceActivityCauses.PushData)
                    activityToStart = CanViewContent(WorkOrderPerformContentType.CommunicationManagement) ? DeviceActivityCauses.CommunicationManagement : DeviceActivityCauses.Installation;
                else if (activityToStart == DeviceActivityCauses.ValveStateManagement)
                    activityToStart = DeviceActivityCauses.ValveConfiguration;

            }

            switch (activityToStart)
            {
                case DeviceActivityCauses.ReadDiagnostics:
                    ChangeContent(WorkOrderPerformContentType.DeviceMain);
                    break;
                case DeviceActivityCauses.Installation:
                    ChangeContent(WorkOrderPerformContentType.Installation);
                    break;
                case DeviceActivityCauses.ResetCurrentDiagnostics:
                    ChangeContent(WorkOrderPerformContentType.ResetCurrentDiagnostics);
                    break;
                case DeviceActivityCauses.CommunicationManagement:
                    ChangeContent(WorkOrderPerformContentType.CommunicationManagement);
                    break;
                case DeviceActivityCauses.ValveConfiguration:
                    ChangeContent(WorkOrderPerformContentType.ValveConfiguration);
                    break;
                case DeviceActivityCauses.FirmwareUpdate:
                    ChangeContent(WorkOrderPerformContentType.FirmwareUpdate);
                    break;
                case DeviceActivityCauses.DataReadings:
                    ChangeContent(WorkOrderPerformContentType.DataReadings);
                    break;

                case DeviceActivityCauses.AdvancedSettings:
                    ChangeContent(WorkOrderPerformContentType.AdvancedSettings);
                    break;

                case DeviceActivityCauses.BatteryChange:
                    ChangeContent(WorkOrderPerformContentType.BatteryChange);
                    break;

                case DeviceActivityCauses.CloneConfiguration:
                    ChangeContent(WorkOrderPerformContentType.CloneConfiguration);
                    break;

                case DeviceActivityCauses.CrossCall:
                    ChangeContent(WorkOrderPerformContentType.CrossCall);
                    break;

                case DeviceActivityCauses.VolumesAlignment:
                    ChangeContent(WorkOrderPerformContentType.VolumesAlignment);
                    break;

                case DeviceActivityCauses.RealTime:
                    ChangeContent(WorkOrderPerformContentType.RealTime);
                    break;

                default:
                    break;
            }

            return null;
        }

        private bool IsCommandBarDeviceActivityCauses(DeviceActivityCauses activity)
        {
            return activity == DeviceActivityCauses.BatteryChangeReset
                || activity == DeviceActivityCauses.CommunicationTest
                || activity == DeviceActivityCauses.PM1Affiliation
                || activity == DeviceActivityCauses.PushData
                || activity == DeviceActivityCauses.ValveStateManagement;
        }

        private WorkOrderContents _contents;

        protected override ObservableCollectionEx<MenuItemViewModel> SetupNavigationMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> navigationItems = new ObservableCollectionEx<MenuItemViewModel>();
            _contents = new WorkOrderContents();

            MenuItemViewModel miDeviceMain = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("Device"), ResourcesHelper.DeviceMainGlypText, CreatePerformCommand(WorkOrderPerformContentType.DeviceMain));
            navigationItems.Add(miDeviceMain);
            _contents.Add(WorkOrderPerformContentType.DeviceMain, miDeviceMain);

            MenuItemViewModel miInstallation = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("NewInstallation"), ResourcesHelper.NewInstallationGlypText, CreatePerformCommand(WorkOrderPerformContentType.Installation));
            navigationItems.Add(miInstallation);
            _contents.Add(WorkOrderPerformContentType.Installation, miInstallation);

            MenuItemViewModel miCommunicationManagement = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("MenuItemCommunicationManagement"), ResourcesHelper.CommunicationManagementGlypText, CreatePerformCommand(WorkOrderPerformContentType.CommunicationManagement));
            _contents.Add(WorkOrderPerformContentType.CommunicationManagement, miCommunicationManagement);
            navigationItems.Add(miCommunicationManagement);

            MenuItemViewModel miConfigureValve = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("ConfigureValve"), ResourcesHelper.ConfigureValveGlypText, CreatePerformCommand(WorkOrderPerformContentType.ValveConfiguration));
            _contents.Add(WorkOrderPerformContentType.ValveConfiguration, miConfigureValve);
            navigationItems.Add(miConfigureValve);

            MenuItemViewModel miResetCurrentDiagnostics = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("ResetCurrentDiagnostics"), ResourcesHelper.ResetCurrentDiagnosticsGlypText, CreatePerformCommand(WorkOrderPerformContentType.ResetCurrentDiagnostics));
            _contents.Add(WorkOrderPerformContentType.ResetCurrentDiagnostics, miResetCurrentDiagnostics);
            navigationItems.Add(miResetCurrentDiagnostics);

            MenuItemViewModel miDataReadings = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("MenuItemReadings"), ResourcesHelper.DataReadingsGlyphText, CreatePerformCommand(WorkOrderPerformContentType.DataReadings));
            _contents.Add(WorkOrderPerformContentType.DataReadings, miDataReadings);
            navigationItems.Add(miDataReadings);

            MenuItemViewModel miFirmwareUpdate = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("FirmwareUpdate"), ResourcesHelper.FirmwareUpdateGlypText, CreatePerformCommand(WorkOrderPerformContentType.FirmwareUpdate));
            _contents.Add(WorkOrderPerformContentType.FirmwareUpdate, miFirmwareUpdate);
            navigationItems.Add(miFirmwareUpdate);

            MenuItemViewModel miCloneConfiguration = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("CloneSettings"), ResourcesHelper.CloneConfigurationGlyphText, CreatePerformCommand(WorkOrderPerformContentType.CloneConfiguration));
            _contents.Add(WorkOrderPerformContentType.CloneConfiguration, miCloneConfiguration);
            navigationItems.Add(miCloneConfiguration);

            MenuItemViewModel miBatteryChange = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("ReplaceBattery"), ResourcesHelper.BatteryChangeGlypText, CreatePerformCommand(WorkOrderPerformContentType.BatteryChange));
            _contents.Add(WorkOrderPerformContentType.BatteryChange, miBatteryChange);
            navigationItems.Add(miBatteryChange);

            MenuItemViewModel miCrossCall = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("CommunicationSettings"), ResourcesHelper.SettingsGlypText, CreatePerformCommand(WorkOrderPerformContentType.CrossCall));
            _contents.Add(WorkOrderPerformContentType.CrossCall, miCrossCall);
            navigationItems.Add(miCrossCall);

            MenuItemViewModel miVolumesAlignment = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("VolumeSettings"), ResourcesHelper.VolumeSettingsGlyphText, CreatePerformCommand(WorkOrderPerformContentType.VolumesAlignment));
            _contents.Add(WorkOrderPerformContentType.VolumesAlignment, miVolumesAlignment);
            navigationItems.Add(miVolumesAlignment);

            MenuItemViewModel miRealTime = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("RealTime"), ResourcesHelper.RealTimeGlyphText, CreatePerformCommand(WorkOrderPerformContentType.RealTime));
            _contents.Add(WorkOrderPerformContentType.RealTime, miRealTime);
            navigationItems.Add(miRealTime);

            MenuItemViewModel miAdvancedSettings = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("AdvancedSettings"), ResourcesHelper.AdvancedSettingsGlyphText, CreatePerformCommand(WorkOrderPerformContentType.AdvancedSettings));
            _contents.Add(WorkOrderPerformContentType.AdvancedSettings, miAdvancedSettings);
            navigationItems.Add(miAdvancedSettings);

            MenuItemViewModel miWorkOrderDetails = new MenuItemViewModel(null, null, ResourcesHelper.FindResourceString("WorkOrderDetails"), ResourcesHelper.WorkOrderDetailsGlyphText, CreatePerformCommand(WorkOrderPerformContentType.WorkOrderDetails));
            miWorkOrderDetails.MenuDataTemplate = ResourcesHelper.FindResourceAs<DataTemplate>("WorkOrderDetailsMenuDataTemplate");
            _contents.Add(WorkOrderPerformContentType.WorkOrderDetails, miWorkOrderDetails);
            navigationItems.Add(miWorkOrderDetails);



            return navigationItems;
        }

        private RelayCommand CreatePerformCommand(WorkOrderPerformContentType contentType)
        {
            return new RelayCommand(() => ChangeContent(contentType), () => CanViewContent(contentType));
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupDotsMenuBarItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = base.SetupDotsMenuBarItems();

            childMenuItems.Insert(0, new ConfigurationViewMenuItem(this, () => true));

            return childMenuItems;
        }

        [MediatorMessageSink(App.MessageCloseView)]
        private void CloseView(CloseViewResult closeResult)
        {
            AppDispatcher.Invoke(new Action(() =>
            {
                try
                {
                    RaiseCloseRequest(new CloseViewRequestEventArgs(closeResult));
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}