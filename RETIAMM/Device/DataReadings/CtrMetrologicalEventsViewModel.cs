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

namespace RETIAMM.Device.DataReadings
{
    public class CtrMetrologicalEventsViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;

        public CtrMetrologicalEventsViewModel()
            : this(null, null, null)
        {
        }

        public CtrMetrologicalEventsViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _workOrder = workOrder;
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

        public ObservableCollectionEx<ReadingCtrMetrologicalEvent> EventLogs { get; protected set; }

        public RETIAMMValueInfo<ReadingCtrMetrologicalEvent> SelectedEventLog { get; protected set; }

        protected override void Initialize()
        {
            EventLogs = new ObservableCollectionEx<ReadingCtrMetrologicalEvent>();
            SelectedEventLog = new RETIAMMValueInfo<ReadingCtrMetrologicalEvent>(this, "SelectedEventLog");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            if (_workOrder.Device.CtrMetrologicalEvents.Value == null)
                _workOrder.Device.CtrMetrologicalEvents.SetValue(new Contracts.Devices.Readings.Events.CtrDownloadedMeterEvents(DateTime.Now, new List<Contracts.Devices.Readings.Events.MeterEvent>()));

            IEnumerable<ReadingCtrMetrologicalEvent> eventlogs = _workOrder.Device.CtrMetrologicalEvents.Value.Records.Select(x => new ReadingCtrMetrologicalEvent(x, _workOrder.Device.Model.Name));

            Bind(eventlogs);

            Validate();
        }

        public void Bind(IEnumerable<ReadingCtrMetrologicalEvent> eventlogs)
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