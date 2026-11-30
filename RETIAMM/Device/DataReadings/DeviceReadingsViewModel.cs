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

namespace RETIAMM.Device.DataReadings
{
    public class DeviceReadingsViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;
        private List<DeviceReading> _readings;

        public DeviceReadingsViewModel()
            : this(null, null, null, null)
        {
        }

        public DeviceReadingsViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder, List<DeviceReading> readings)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _workOrder = workOrder;
                _readings = readings;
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

        public ObservableCollectionEx<ReadingDeviceLog> DeviceReadings { get; protected set; }
        public RETIAMMValueInfo<ReadingDeviceLog> SelectedDeviceReading { get; protected set; }

        protected override void Initialize()
        {
            DeviceReadings = new ObservableCollectionEx<ReadingDeviceLog>();
            this.SelectedDeviceReading = new RETIAMMValueInfo<ReadingDeviceLog>(this, "SelectedDeviceReading");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            if (_readings == null)
                _readings = new List<DeviceReading>();

            IEnumerable<ReadingDeviceLog> readingDeviceLogs = _readings.Select(x => new ReadingDeviceLog(x));

            Bind(readingDeviceLogs);

            Validate();
        }

        public void Bind(IEnumerable<ReadingDeviceLog> readingDeviceLogs)
        {
            DeviceReadings.ClearAndAddRange(readingDeviceLogs.OrderByDescending(y => y.GetDisplayDateTime()));
        }

        private void PerformDeviceReadingSelection()
        {
            try
            {
                if (SelectedDeviceReading.Value != null)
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
            SelectedDeviceReading.SetValue(null);
        }

        public RelayCommand SelectedDeviceReadingCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SelectedDeviceReadingCommand = new RelayCommand(() => PerformDeviceReadingSelection());
            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}