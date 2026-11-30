using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Comm;
using RETIAMM.Contracts.Apm;
using System.Threading;
using RETIAMM.MVVM.Commands;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using System.Windows.Media;
using System.Globalization;
using RETIAMM.BL.Settings;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class ModemDiagnosticsRealTimeForEnigmaViewModel : DeviceActivityReadBaseViewModel, IExclusiveAccessConsumer
    {
        private DevicePoller _poller;
        private int _pollIntervalMsecs;
        private ManualResetEvent _mreExclusiveAccessQueryCancel;

        public ModemDiagnosticsRealTimeForEnigmaViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.ModemDiagnosticsRealTime, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            LocalTime = new DeviceValueInfo<DateTime?>(this, "LocalTime", vi => new DeviceLocalTimeBehavior(vi));
            DeviceStatus = new DeviceValueInfo<DeviceStatus>(this, "DeviceStatus", vi => new DeviceStatusBehavior(vi));

            ModemStatus = new DeviceValueInfo<string>(this, "ModemStatus", vi => new DeviceDefaultBehavior(vi));
            GSMSignal = new DeviceValueInfo<string>(this, "GSMSignal", vi => new GSMSignaldBmBehavior(vi));
            ModemConfigurationStatus = new DeviceValueInfo<string>(this, "ModemConfigurationStatus", vi => new DeviceDefaultBehavior(vi));

            LoadDemographicsData();

            _mreExclusiveAccessQueryCancel = new ManualResetEvent(false);
            _poller = new DevicePoller(
                        ExclusiveAccessCaller,
                        () => _pollIntervalMsecs,
                        () =>
                        {
                            try
                            {
                                ShowLoadingIndicator();

                                using (var holder = DeviceCommunicator.Instance.GetExclusiveAccess(this))
                                {
                                    if (holder.ContextAcquired)
                                    {
                                        Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
                                        using (ITask<Exception> tWrite = DeviceActivityTaskFactory.Create(Activity, holder.Context.Adapter))
                                            tWrite.ExecuteSync();
                                        AppDispatcher.BeginInvoke(new Action(() =>
                                        {
                                            try
                                            {
                                                BindDeviceValues();
                                            }
                                            catch (Exception ex)
                                            {
                                                TULogger.WriteError(ex);
                                                //intentionally not rethrown
                                            }
                                        }));
                                    }
                                }

                                HideLoadingIndicator();
                            }
                            catch (Exception ex)
                            {
                                TULogger.WriteError(ex);
                                //intentionally not rethrown
                            }
                        });



            HeaderTitle = ResourcesHelper.FindResourceString("ModemDiagnosticsRealTime");
            HeaderIcon = null;
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            BindDeviceValues();

            UpdatePollInterval();
            _poller.Play();

            Validate();
        }

        private void BindDeviceValues()
        {
            var device = WorkOrder.Device;
            var enigmaValues = device.Enigma;

            string modemStatusDescription = null;
            
            LocalTime.SetValue(device.LocalTime.IsValid ? device.LocalTime.Value : (DateTime?)null, device.LocalTime.ValueException, device.LocalTime.IsExpected);
            LocalTime.IsExpected = (DateTime.Now - device.LocalTime.Value).TotalMinutes < RETIAMMSettings.MaxDeviceDateTimeDeviationMinutes;

            DeviceStatus.GetValuesFrom(device.Status);


            if (enigmaValues.ModemStatus.IsValid)
            {
                if (Enum.IsDefined(typeof(EnigmaModemStatus), enigmaValues.ModemStatus.Value))
                    modemStatusDescription = ContractsResources.GetLocalizedDBDescription(enigmaValues.ModemStatus.Value);
                else
                    modemStatusDescription = string.Format(CultureInfo.InvariantCulture, ClientResources.FindResourceString("UnknownMask"), (byte)enigmaValues.ModemStatus.Value);
            }

            ModemStatus.SetValue(modemStatusDescription);
            ModemStatus.Behavior.Description = modemStatusDescription;

            if (enigmaValues.ModemStatus.Value == EnigmaModemStatus.Blocked)
            {
                ModemStatus.Behavior.Background = ResourcesHelper.DeviceErrorBrush;
                ModemStatus.Behavior.Foreground = new SolidColorBrush(Colors.White);
            }

            GSMSignal.SetValue(WorkOrder.Device.GSMSignal.Value.ToString(), WorkOrder.Device.GSMSignal.ValueException, true);
            GSMSignal.Behavior.Description = WorkOrder.Device.GSMSignal.IsValid ? WorkOrder.Device.GSMSignal.Value.ToString() : string.Empty;

            string modemConfigurationStatusDescription = null;

            if (enigmaValues.ModemConfigurationStatus.IsValid)
            {
                if (Enum.IsDefined(typeof(EnigmaModemConfigurationStatus), enigmaValues.ModemConfigurationStatus.Value))
                    modemConfigurationStatusDescription = ContractsResources.GetLocalizedDBDescription(enigmaValues.ModemConfigurationStatus.Value);
                else
                    modemConfigurationStatusDescription = string.Format(CultureInfo.InvariantCulture, ClientResources.FindResourceString("UnknownMask"), (byte)enigmaValues.ModemConfigurationStatus.Value);
            }

            ModemConfigurationStatus.SetValue(modemConfigurationStatusDescription);
            ModemConfigurationStatus.Behavior.Description = modemConfigurationStatusDescription;
        }

        private void UpdatePollInterval()
        {
            _pollIntervalMsecs = 5000;
            _poller.NotifyIntervalChanged();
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

        public string ExclusiveAccessCaller { get { return "DRONE KOMPACT MODEM DIAGNOSTICS REAL TIME"; } }

        public int? ExclusiveAccessTimeoutMsecs { get { return Timeout.Infinite; } }

        public bool ExclusiveAccessSilently { get { return true; } }

        public ManualResetEvent ExclusiveAccessQueryCancel { get { return _mreExclusiveAccessQueryCancel; } }

        public DeviceValueInfo<DateTime?> LocalTime { get; protected set; }

        public DeviceValueInfo<DeviceStatus> DeviceStatus { get; protected set; }

        public DeviceValueInfo<string> ModemStatus { get; protected set; }

        public DeviceValueInfo<string> GSMSignal { get; protected set; }

        public DeviceValueInfo<string> ModemConfigurationStatus { get; protected set; }

        public RelayCommand CloseCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CloseCommand = new RelayCommand(() => PerformClose());
        }

        private void PerformClose()
        {
            try
            {
                RaiseCloseRequest(MVVM.Views.CloseViewResult.OK);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupDotsMenuBarItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = base.SetupDotsMenuBarItems();

            childMenuItems.Insert(0, new ConfigurationViewMenuItem(this, () => true));

            return childMenuItems;
        }

        public override void Dispose()
        {
            _poller.Dispose();
            _mreExclusiveAccessQueryCancel.Dispose();

            base.Dispose();
        }
    }
}
