using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Comm.Ctr.Attributes;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.IEC21;
using RETIAMM.Comm.IEC21.Layers;

namespace RETIAMM.Comm.Tasks.IEC21
{
    public class PingDeviceForIEC21ActivityTask : DeviceActivityTaskBaseForIEC21<Exception>
    {
        private const int DefaultPingDurationMsecs = 2500;

        public PingDeviceForIEC21ActivityTask(IEC21DeviceAdapter adapter)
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
                    cnnStatus = Adapter.ConnectTalker(1000, 0, DefaultPingDurationMsecs,
                                                        IEC21Settings.DefaultMetersitBaudRate, IEC21Settings.DefaultMetersitStopBits,
                                                        IEC21Settings.DefaultMetersitHandshake);
                else
                    cnnStatus = ConnectionStatus.Connected;

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<IEC21Settings>());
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