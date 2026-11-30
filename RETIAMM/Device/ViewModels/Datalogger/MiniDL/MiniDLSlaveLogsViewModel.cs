using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Commands;
using RETIAMM.Contracts.Devices.Readings.Logging;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLSlaveLogsViewModel : RETIAMMViewModelBase
    {
        private MiniDLDownloadedLogRecords _slaveLogRecords;

        public MiniDLSlaveLogsViewModel()
            : this(null, null, null)
        {
        }

        public MiniDLSlaveLogsViewModel(RETIAMMViewModelBase parent, string propertyName, MiniDLDownloadedLogRecords slaveLogRecords)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _slaveLogRecords = slaveLogRecords;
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

        public ObservableCollectionEx<MiniDLSlaveLogViewModel> SlaveLog { get; protected set; }
        public RETIAMMValueInfo<MiniDLSlaveLogViewModel> SelectedSlaveLogItem { get; protected set; }

        protected override void Initialize()
        {
            SlaveLog = new ObservableCollectionEx<MiniDLSlaveLogViewModel>();
            SelectedSlaveLogItem = new RETIAMMValueInfo<MiniDLSlaveLogViewModel>(this, "SelectedSlaveLogItem");
        }

        protected override void Bind()
        {
            base.Bind();

            IEnumerable<MiniDLSlaveLogViewModel> _readingMiniDLLogs = _slaveLogRecords.Records.Select(x => new MiniDLSlaveLogViewModel(this, x.Values, x.TimeStamp));
            SlaveLog.ClearAndAddRange(_readingMiniDLLogs);

            Validate();
        }

        private void PerformLogSelection()
        {
            try
            {
                if (SelectedSlaveLogItem.Value != null)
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
            SelectedSlaveLogItem.SetValue(null);
        }

        public RelayCommand SelectedSlaveLogCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SelectedSlaveLogCommand = new RelayCommand(() => PerformLogSelection());
            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}