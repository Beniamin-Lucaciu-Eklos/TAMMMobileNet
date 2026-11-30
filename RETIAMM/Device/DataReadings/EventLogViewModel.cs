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
    public class EventLogViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;

        public EventLogViewModel()
            : this(null, null, null)
        {
        }

        public EventLogViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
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

        public ObservableCollectionEx<ReadingEventLog> EventLogs { get; protected set; }

        public RETIAMMValueInfo<ReadingEventLog> SelectedEventLog { get; protected set; }

        protected override void Initialize()
        {
            EventLogs = new ObservableCollectionEx<ReadingEventLog>();
            this.SelectedEventLog = new RETIAMMValueInfo<ReadingEventLog>(this, "SelectedEventLog");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            if (_workOrder.Device.EventLogBookCaptureObjects.Value == null)
                _workOrder.Device.EventLogBookCaptureObjects.SetValue(new List<Contracts.Devices.Readings.Events.EventLogBookCaptureObjects>());

            IEnumerable<ReadingEventLog> eventlogs = _workOrder.Device.EventLogBookCaptureObjects.Value.Select(x => new ReadingEventLog(x.EventCode, x.UnixTime));

            Bind(eventlogs);

            Validate();
        }

        public void Bind(IEnumerable<ReadingEventLog> eventlogs)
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