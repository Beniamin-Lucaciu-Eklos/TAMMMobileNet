using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Commands;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.BL.Devices.Readings;

namespace RETIAMM.Device.DataReadings.Enrolling
{
    public class EnrollingDetectedListViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;
        private List<EnrollingCaptureObjects> _captureObjects;

        public EnrollingDetectedListViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder, List<EnrollingCaptureObjects> captureObjects)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _workOrder = workOrder;
                _captureObjects = captureObjects;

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

        public RETIAMMValueInfo<string> ContentTitle { get; protected set; }

        public ObservableCollectionEx<EnrollingDetectedListModel> EnrollingDetectedLogs { get; protected set; }

        public RETIAMMValueInfo<EnrollingDetectedListModel> SelectedEnrollingDetectedLogs { get; protected set; }

        protected override void Initialize()
        {
            ContentTitle = new RETIAMMValueInfo<string>(this, "ContentTitle");
            EnrollingDetectedLogs = new ObservableCollectionEx<EnrollingDetectedListModel>();
            this.SelectedEnrollingDetectedLogs = new RETIAMMValueInfo<EnrollingDetectedListModel>(this, "SelectedEnrollingDetectedLogs");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            if (_captureObjects == null)
                _captureObjects = new List<EnrollingCaptureObjects>();

            IEnumerable<EnrollingDetectedListModel> enrollingEntries = _captureObjects.Select(x => new EnrollingDetectedListModel(x.PeerLdn, x.FirstDetectedUnixTime));

            Bind(enrollingEntries);
        }

        public void Bind(IEnumerable<EnrollingDetectedListModel> enrollingEntries)
        {
            EnrollingDetectedLogs.ClearAndAddRange(enrollingEntries.OrderByDescending(y => y.GetDisplayDateTime()));
        }

        private void PerformEventLogSelection()
        {
            try
            {
                if (SelectedEnrollingDetectedLogs.Value != null)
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
            SelectedEnrollingDetectedLogs.SetValue(null);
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