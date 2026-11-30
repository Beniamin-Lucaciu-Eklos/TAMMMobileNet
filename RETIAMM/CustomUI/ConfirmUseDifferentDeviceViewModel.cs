using RETIAMM.Common;
using RETIAMM.Device;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.CustomUI
{
    public class ConfirmUseDifferentDeviceViewModel : RETIAMMViewModelBase
    {
        public ConfirmUseDifferentDeviceViewModel()
            : base(null, null, false)
        {
            Initialize();
            CreateCommands();
        }

        protected override void Initialize()
        {
            ExpectedSerialNumber = new DeviceValueInfo<string>(this, "ExpectedSerialNumber");
            DetectedSerialNumber = new DeviceValueInfo<string>(this, "DetectedSerialNumber");
        }

        public void Bind(string expectedSerialNumber, string detectedSerialNumber)
        {
            base.Bind();

            ExpectedSerialNumber.SetValue(expectedSerialNumber);
            ExpectedSerialNumber.Behavior.Description = expectedSerialNumber;

            DetectedSerialNumber.SetValue(detectedSerialNumber);
            DetectedSerialNumber.Behavior.Description = detectedSerialNumber;
        }

        private void PerformContinue()
        {
            try
            {
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.OK);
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
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.Cancel);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public DeviceValueInfo<string> ExpectedSerialNumber { get; protected set; }

        public DeviceValueInfo<string> DetectedSerialNumber { get; protected set; }

        public RelayCommand CancelCommand { get; protected set; }

        public RelayCommand ContinueCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CancelCommand = new RelayCommand(() => PerformCancel());
            ContinueCommand = new RelayCommand(() => PerformContinue());
        }
    }
}
