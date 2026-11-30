using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class PM1PushSetupForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public PM1PushSetupForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                OnProgressChanged(ClientResources.GetResourceString("StartCommunication"), 0);

                Adapter.ConnectTalkerWithIdentity(false, null);

                ChangeCancelable(false);
                try
                {
                    PreparePendingOperations();
                    PerformPendingSequenceOperations();
                    WaitWithProgress(15, ClientResources.GetResourceString("StartPushData"));
                }
                finally
                {
                    ChangeCancelable(true);
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PSH_A);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}