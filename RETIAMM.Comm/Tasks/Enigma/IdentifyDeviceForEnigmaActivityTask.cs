using RETIAMM.Comm.Enigma;
using RETIAMM.Contracts.Apm;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Enigma
{
    public class IdentifyDeviceForEnigmaActivityTask : DeviceActivityTaskBaseForEnigma<Exception>
    {
        public IdentifyDeviceForEnigmaActivityTask(EnigmaDeviceAdapter adapter)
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

                ConnectionStatus cnnStatus;

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                    cnnStatus = Adapter.ConnectTalker();
                else
                    cnnStatus = ConnectionStatus.Connected;

                Adapter.Device.Model.Attach(EnigmaOperationMapResolver.DoIt(Adapter.Device.Model.Name));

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

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}