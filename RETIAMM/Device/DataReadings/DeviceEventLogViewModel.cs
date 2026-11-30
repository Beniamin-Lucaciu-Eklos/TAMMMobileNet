using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Commands;
using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.DataReadings
{
    public class DeviceEventLogViewModel : RETIAMMViewModelBase
    {
        IDeviceModel Model;

        public DeviceEventLogViewModel(IDeviceModel model)
            : this(model, null, null, DeviceEventKind.Standard, null)
        {
        }

        public DeviceEventLogViewModel(IDeviceModel model, RETIAMMViewModelBase parent, string propertyName, DeviceEventKind deviceEventKind, List<DeviceEvent> deviceEvents)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                Model = model;
                DeviceEventKind = deviceEventKind;
                DeviceEvents = deviceEvents;
                Initialize();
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

        public DeviceEventKind DeviceEventKind { get; protected set; }

        public List<DeviceEvent> DeviceEvents { get; protected set; }

        public ObservableCollectionEx<ReadingDeviceEvent> EventLogs { get; protected set; }

        public RETIAMMValueInfo<ReadingDeviceEvent> SelectedEventLog { get; protected set; }

        protected override void Initialize()
        {
            EventLogs = new ObservableCollectionEx<ReadingDeviceEvent>();
            this.SelectedEventLog = new RETIAMMValueInfo<ReadingDeviceEvent>(this, "SelectedEventLog");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            if (DeviceEvents == null)
                DeviceEvents = new List<DeviceEvent>();

            IEnumerable<ReadingDeviceEvent> eventlogs = DeviceEvents.Select(x => new ReadingDeviceEvent(Model, x));

            Bind(eventlogs);

            Validate();
        }

        public void Bind(IEnumerable<ReadingDeviceEvent> eventlogs)
        {
            EventLogs.ClearAndAddRange(eventlogs.OrderByDescending(y => y.GetDisplayDateTime()));
        }

        private void PerformEventLogSelection()
        {
            try
            {
                if (SelectedEventLog.Value != null)
                {

                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void PerformCancel()
        {
            try
            {
                ClearContent();
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.Cancel);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ClearContent()
        {
            SelectedEventLog.SetValue(null);
        }     

        public RelayCommand SelectedReadingEventLogCommand { get; private set; }

        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SelectedReadingEventLogCommand = new RelayCommand(() => PerformEventLogSelection());
            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}