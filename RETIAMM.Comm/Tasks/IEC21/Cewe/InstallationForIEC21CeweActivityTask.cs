using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Comm.IEC21;

namespace RETIAMM.Comm.Tasks.IEC21.Cewe
{
    public class InstallationForIEC21CeweActivityTask : DeviceActivityTaskBaseForIEC21<Exception>
    {
        public InstallationForIEC21CeweActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }


        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker(IEC21Settings.DefaultTimeout, IEC21Settings.DefaultRetries, null,
                        IEC21Settings.DefaultCeweBaudRate, IEC21Settings.DefaultCeweStopBits, IEC21Settings.DefaultCeweHandshake);
                
                PreparePendingOperations();
                PerformPendingSequenceOperations();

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
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingClockOperations(device);
        }

        private void PreparePendingClockOperations(IDevice device)
        {
            PreparePendingOperation(DeviceOperationType.CLO_S, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
