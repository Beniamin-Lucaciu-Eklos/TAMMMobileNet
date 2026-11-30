using RETIAMM.Common.WorkOrder;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Device.ViewModels;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Device.Views;
using RETIAMM.Contracts.Devices;
using RETIAMM.BL.Settings;

namespace RETIAMM.Device.ActivityPerformers
{
    public class CommunicationTestActivityPerformer : SmartDeviceActivityPerformer
    {
        public CommunicationTestActivityPerformer(IWorkOrder workOrder)
            : base(workOrder, workOrder.CreateActivityIfNeeded(DeviceActivityCauses.CommunicationTest))
        {
        }

        public override void OnExecutionResult(IDeviceActivityPerformEventArgs e)
        {
            try
            {
                if (e.Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable
                    && ShowLastDeviceConnectionWithSAC(e.Activity.Device))
                {
                    using (LastDeviceConnectionWithSACViewModel vmLastMDMConnections = new LastDeviceConnectionWithSACViewModel(null, "LastDeviceConnectionWithWebService", e.Activity.Device))
                    {
                        WindowHelper.ShowDialog<LastDeviceConnectionWithSACView, LastDeviceConnectionWithSACViewModel>(null, vmLastMDMConnections);
                    }

                    e.IsShowOutputToUser = false;
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private bool ShowLastDeviceConnectionWithSAC(IDevice device)
        {
            return  device.Model.Supports(SequenceModelParam.POSTSEQUENCE_COMMUNICATION_TEST_VERIFY_SAC_CONNECTIONS)
                    && CFGNEGDB.IsSacModuleEnabled(App.UserContext.IDN);
        }
    }
}