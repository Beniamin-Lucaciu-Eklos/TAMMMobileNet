using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Comm.Ctr;
using RETIAMM.Common.Comm.Layers;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class PingDeviceForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        private const uint DefaultPingDurationMsecs = 2500;

        private const int IdentificationTimeout = 1000;

        public PingDeviceForCtrActivityTask(CtrDeviceAdapter adapter)
            : base(adapter, null)
        {
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                IdentifyDeviceForCtrActivityTask.PerformIdentification(this, Adapter, asyncResult);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<CtrSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return null; } }
    }
}