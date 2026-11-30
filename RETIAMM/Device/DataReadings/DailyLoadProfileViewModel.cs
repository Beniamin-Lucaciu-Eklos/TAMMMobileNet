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
    public class DailyLoadProfileViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;

        public DailyLoadProfileViewModel()
            : this(null, null, null)
        {
        }

        public DailyLoadProfileViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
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

        public ObservableCollectionEx<DailyLoadProfileReading> DailyLoadProfileReadings { get; protected set; }
        public RETIAMMValueInfo<DailyLoadProfileReading> SelectedDailyLoadProfileReading { get; protected set; }

        protected override void Initialize()
        {
            DailyLoadProfileReadings = new ObservableCollectionEx<DailyLoadProfileReading>();
            this.SelectedDailyLoadProfileReading = new RETIAMMValueInfo<DailyLoadProfileReading>(this, "SelectedDailyLoadProfileReading");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            if (_workOrder.Device.DailyLoadProfileCaptureObjects.Value == null)
                _workOrder.Device.DailyLoadProfileCaptureObjects.SetValue(new List<Contracts.Devices.Readings.Billing.DailyLoadProfileCaptureObjects>());

            IEnumerable<DailyLoadProfileReading> dailyLoadProfileReading = _workOrder.Device.DailyLoadProfileCaptureObjects.Value.Select(x => new DailyLoadProfileReading
            {
                VolumeUnitMeasure = x.VB,
                TotalVolumeUnderAlarmUnitMeasure = x.VE,
                LocalTime = x.UnixTime.ToLocalTime()
            });

            Bind(dailyLoadProfileReading);

            Validate();
        }

        public void Bind(IEnumerable<DailyLoadProfileReading> dailyLoadProfileReading)
        {
            DailyLoadProfileReadings.ClearAndAddRange(dailyLoadProfileReading.OrderByDescending(y => y.GetDisplayDateTime()));
        }

        private void PerformDailyLoadProfileReadingSelection()
        {
            try
            {
                if (SelectedDailyLoadProfileReading.Value != null)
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
            SelectedDailyLoadProfileReading.SetValue(null);
        }

        public RelayCommand SelectedDailyLoadProfileReadingCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SelectedDailyLoadProfileReadingCommand = new RelayCommand(() => PerformDailyLoadProfileReadingSelection());
            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}