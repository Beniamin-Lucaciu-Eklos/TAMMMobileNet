using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Comm.Enigma;
using RETIAMM.Contracts.WorkOrder;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Tasks.Enigma
{
    public class ReadDeviceContentForEnigmaActivityTask : DeviceActivityTaskBaseForEnigma<Exception>
    {
        public ReadDeviceContentForEnigmaActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                _structuresExecution.Clear();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker();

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
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.FWS_A);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K75_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K77_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K76_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K61_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K60_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K62_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K63_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K64_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K65_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K66_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K67_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K68_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K69_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K6A_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K6B_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K6C_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K6D_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K6E_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.LGI_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
