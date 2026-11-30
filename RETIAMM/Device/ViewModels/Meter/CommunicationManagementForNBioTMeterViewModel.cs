using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.ActivityPerformers;
using RETIAMM.Device.Views;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Views;
using System;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class CommunicationManagementForNBioTMeterViewModel : CommunicationManagementForMeterViewModel
    {
        public CommunicationManagementForNBioTMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void SetupValidations()
        {
            base.BaseSetupValidations();

            this.AddValidationForAPN(APN, () => WorkOrder, false);

            this.AddValidationForPLMN(PLMN, () => WorkOrder, false);
        }

        private void ExecuteSacCommunicationTestWithCommunicationParameters()
        {
            try
            {
                using (SacCommunicationTestWithCommunicationParametersViewModel vmSacCommunicationTestWithCommunicationParameters = new SacCommunicationTestWithCommunicationParametersViewModel(null, " SacCommunicationTestWithCommunicationParameters", WorkOrder))
                {
                    WindowHelper.ShowDialog<SacCommunicationTestWithCommunicationParametersView, SacCommunicationTestWithCommunicationParametersViewModel>(null, vmSacCommunicationTestWithCommunicationParameters);

                    if (vmSacCommunicationTestWithCommunicationParameters.CloseViewResult == CloseViewResult.OK)
                    {
                        var performer = new CommunicationTestActivityPerformer(WorkOrder);

                        IDeviceValues values = performer.Activity.ValuesForWriting;
                        vmSacCommunicationTestWithCommunicationParameters.OnSetupActivityForWriting(values);

                        Proceed(performer);
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public override void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest)
        {
            if (Activity.CAU != DeviceActivityCauses.Installation)
            {
                eProgressRequest.CanContinue = true;
            }
            else
            {
                try
                {
                    base.OnProgressRequestConfirmation(eProgressRequest);

                    if (UIDeviceRules.IsSacCommunicationTestWithCommunicationParametersSupported(Activity.Device.Model) && Activity.CAU == DeviceActivityCauses.Installation)
                    {
                        AppDispatcher.Invoke(new Action(() =>
                        {
                            using (SacCommunicationTestWithCommunicationParametersViewModel vmSacCommunicationTestWithCommunicationParameters = new SacCommunicationTestWithCommunicationParametersViewModel(this, "SacCommunicationTestWithCommunicationParameters", WorkOrder))
                            {
                                WindowHelper.ShowDialog<SacCommunicationTestWithCommunicationParametersView, SacCommunicationTestWithCommunicationParametersViewModel>(vmSacCommunicationTestWithCommunicationParameters);
                                eProgressRequest.CanContinue = vmSacCommunicationTestWithCommunicationParameters.IsValid;
                            }
                        }));
                    }
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SacCommunicationTestWithCommunicationParametersCommand = new RelayCommand(() => ExecuteSacCommunicationTestWithCommunicationParameters());
        }

        public RelayCommand SacCommunicationTestWithCommunicationParametersCommand { get; protected set; }
    }
}
