using RETIAMM.Common;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.Firmware
{
    public class FirmwareActivateConfirmationViewModel : RETIAMMViewModelBase
    {
        private string _message;

        public FirmwareActivateConfirmationViewModel(RETIAMMViewModelBase parent, string propertyName, string message)
            : this(parent, propertyName, message, cancelable: true)
        {
        }

        public FirmwareActivateConfirmationViewModel(RETIAMMViewModelBase parent, string propertyName, string message, bool cancelable)
        : base(parent, propertyName, validateAfterUILoaded: false)
        {
            _message = message;

            Initialize();
            Bind();
            IsCancelCommandAvailable.Value = cancelable;

            CreateCommands();
            EnsureMenuItems();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            Message = new ObservableValue<string>("Message");
            IsCancelCommandAvailable = new ObservableValue<bool>("IsCancelCommandAvailable");
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            Message.Value = _message;

            Validate();
        }

        public bool IsConfirmed { get; private set; }

        private ProceedResult Proceed()
        {
            try
            {
                IsConfirmed = true;
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.OK);
                return new ProceedResult(true);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
                return new ProceedResult(false);
            }
        }

        private void PerformCancel()
        {
            try
            {
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.Cancel);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public ObservableValue<string> Message { get; private set; }
        public ObservableValue<bool> IsCancelCommandAvailable { get; private set; }

        public RelayCommand ProceedCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ProceedCommand = new RelayCommand(() => { Proceed(); });
            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}