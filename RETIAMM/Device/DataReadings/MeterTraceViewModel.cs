using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Commands;
using RETIAMM.Contracts.Devices.Readings.Trace;
using RETIAMM.BL.Devices.Readings;

namespace RETIAMM.Device.DataReadings
{
    public class MeterTraceViewModel : RETIAMMViewModelBase
    {
        protected DownloadedMeterTrace _downloadedMeterTrace;
        protected ReadingMeterTraceKind _kind;

        public MeterTraceViewModel(RETIAMMViewModelBase parent, string propertyName, ReadingMeterTraceKind kind, DownloadedMeterTrace downloadedMeterTrace)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _downloadedMeterTrace = downloadedMeterTrace;
                _kind = kind;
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

        public ObservableCollectionEx<ReadingMeterTrace> MeterTraces { get; protected set; }
        public RETIAMMValueInfo<ReadingMeterTrace> SelectedMeterTrace { get; protected set; }

        protected override void Initialize()
        {
            MeterTraces = new ObservableCollectionEx<ReadingMeterTrace>();
            this.SelectedMeterTrace = new RETIAMMValueInfo<ReadingMeterTrace>(this, "SelectedMeterTrace");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            if (_downloadedMeterTrace == null)
                _downloadedMeterTrace = new DownloadedMeterTrace(DateTime.Now, new List<MeterTrace>());

            IEnumerable<ReadingMeterTrace> meterTraces = _downloadedMeterTrace.Records.Select(x => new ReadingMeterTrace(_kind, x));

            Bind(meterTraces);

            Validate();
        }

        public void Bind(IEnumerable<ReadingMeterTrace> meterTraces)
        {
            MeterTraces.ClearAndAddRange(meterTraces.OrderByDescending(y => y.GetDisplayDateTime()));
        }

        private void PerformMeterTraceSelection()
        {
            try
            {
                if (SelectedMeterTrace.Value != null)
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
            SelectedMeterTrace.SetValue(null);
        }

        public RelayCommand SelectMeterTraceCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SelectMeterTraceCommand = new RelayCommand(() => PerformMeterTraceSelection());
            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}