using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Comm;
using System.Globalization;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Helpers;
using System.Threading;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class RealTimeForEnigmaViewModel : DeviceActivityReadBaseViewModel, IExclusiveAccessConsumer
    {
        private DevicePoller _poller;
        private int _pollIntervalMsecs;
        private ManualResetEvent _mreExclusiveAccessQueryCancel;
        private RealTimeViewState _realTimeViewState;

        public RealTimeForEnigmaViewModel(WorkOrderPerformViewModel parent, ViewState viewState)
            : base(parent, viewState, DeviceActivityCauses.RealTime, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            _realTimeViewState = ViewState.Value as RealTimeViewState ?? new RealTimeViewState();
            ViewState.Value = _realTimeViewState;

            LoadDemographicData();
            _mreExclusiveAccessQueryCancel = new ManualResetEvent(false);
            bool isFirstTime = true;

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
                                        SequenceModelParam smp = isFirstTime ? SequenceModelParam.SEQUENCE_READ_CONFIG_PLUS_CHANNELS : SequenceModelParam.SEQUENCE_DEFAULT;
                                        Activity.CreateSequenceIfNeededAndMakeCurrent(smp);
                                        using (ITask<Exception> tRead = DeviceActivityTaskFactory.Create(Activity, holder.Context.Adapter))
                                            tRead.ExecuteSync();
                                        isFirstTime = false;
                                        AppDispatcher.BeginInvoke(new Action(() =>
                                        {
                                            try
                                            {
                                                LastChannelsReadings.Bind(WorkOrder.Device.Enigma);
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

            SelectedRefreshInterval = new RETIAMMValueInfo<KVPair<EnigmaRefreshIntervals, string>>(this, "SelectedRefreshInterval");
            SelectedRefreshInterval.ValueChanged += new EventHandler<EventArgs>(SelectedRefreshInterval_ValueChanged).MakeWeak(eh => SelectedRefreshInterval.ValueChanged -= eh);

            SetDefaultSelectedRefreshInterval();

            LastChannelsReadings = new ChannelsReadingsForEnigmaViewModel(this, "LastChannelsReadings");

            HeaderTitle = ResourcesHelper.FindResourceString("RealTime");
            HeaderIcon = null;
        }

        private void LoadDemographicData()
        {
            RefreshIntervals = ObservableCollectionsHelper.UIEnigmaRefreshIntervals();
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            LastChannelsReadings.Bind(WorkOrder.Device.Enigma);

            UpdatePollInterval();
            _poller.Play();

            Validate();
        }

        private void SetDefaultSelectedRefreshInterval()
        {
            if (_realTimeViewState.RefreshInterval != null)
                SelectedRefreshInterval.SetValue(RefreshIntervals.FirstOrDefault(x => x.Key == _realTimeViewState.RefreshInterval.Value));
            else
                SelectedRefreshInterval.SetValue(RefreshIntervals.FirstOrDefault(x => x.Key == EnigmaRefreshIntervals.ThirtySeconds));
        }

        private void SelectedRefreshInterval_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                UpdatePollInterval();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void UpdatePollInterval()
        {
            _realTimeViewState.RefreshInterval = SelectedRefreshInterval.Value.With(x => x.Key);

            int selectedSeconds;
            switch (SelectedRefreshInterval.Value.With(x => x.Key))
            {
                case EnigmaRefreshIntervals.OneSecond:
                    selectedSeconds = 1;
                    break;
                case EnigmaRefreshIntervals.TenSeconds:
                    selectedSeconds = 10;
                    break;
                case EnigmaRefreshIntervals.SixtySeconds:
                    selectedSeconds = 60;
                    break;
                case EnigmaRefreshIntervals.ThirtySeconds:
                default:
                    selectedSeconds = 30;
                    break;
            }

            _pollIntervalMsecs = selectedSeconds * 1000;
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

        public string ExclusiveAccessCaller { get { return "DRONE KOMPACT REAL TIME"; } }

        public int? ExclusiveAccessTimeoutMsecs { get { return Timeout.Infinite; } }

        public bool ExclusiveAccessSilently { get { return true; } }

        public ManualResetEvent ExclusiveAccessQueryCancel { get { return _mreExclusiveAccessQueryCancel; } }

        public RETIAMMValueInfo<KVPair<EnigmaRefreshIntervals, string>> SelectedRefreshInterval { get; protected set; }

        public ObservableCollectionEx<KVPair<EnigmaRefreshIntervals, string>> RefreshIntervals { get; protected set; }

        public ChannelsReadingsForEnigmaViewModel LastChannelsReadings { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();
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

        private class RealTimeViewState : IDisposable
        {
            public EnigmaRefreshIntervals? RefreshInterval { get; set; }

            public void Dispose()
            {
            }
        }
    }
}
