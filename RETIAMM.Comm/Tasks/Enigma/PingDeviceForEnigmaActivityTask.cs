using RETIAMM.Comm.Enigma;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common.Devices;
using RETIAMM.Common;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Enigma
{
    public class PingDeviceForEnigmaActivityTask : DeviceActivityTaskBaseForEnigma<Exception>
    {
        private const uint DefaultPingDurationMsecs = 2500;

        public PingDeviceForEnigmaActivityTask(EnigmaDeviceAdapter adapter)
            : base(adapter, null)
        {
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<EnigmaSettings>());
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