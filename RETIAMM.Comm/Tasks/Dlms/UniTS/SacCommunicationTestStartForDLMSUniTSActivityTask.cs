using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Tasks.Dlms;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class SacCommunicationTestStartForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private bool _mustDelay;
        private bool _isCritical;

        public SacCommunicationTestStartForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationType.TCO_A);
            opeStartTest.IsCritical = _isCritical;

            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest"), 0))
                    throw new TaskCanceledException();

                if (_mustDelay)
                    WaitWithProgress(5, ClientResources.GetResourceString("StartComunicationTest"));

                Adapter.ConnectTalkerWithIdentity(false, null);

                try
                {
                    PerformOperation(opeStartTest);

                    if (opeStartTest.Result == DeviceOperationResult.Successful)
                    {
                        if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                            WaitWithProgress(Activity.Device.Model.CommunicationTestAfterWritingDelaySeconds, ClientResources.GetResourceString("CommunicationTestInProgress"));
                        else
                            WaitWithProgress(3, ClientResources.GetResourceString("CommunicationTestInProgress"));
                    }
                }
                finally
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

                asyncResult.SetAsCompleted(null, false);

            }
            catch (Exception ex)
            {
                try
                {
                    opeStartTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }
                catch
                {
                    //intentionally empty
                }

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
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}