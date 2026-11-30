using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System.Globalization;
using RETIAMM.Comm.Ctr;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Ctr.Layers;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class VolumesAlignmentForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        public VolumesAlignmentForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                IDevice device = Activity.Device;
                IDeviceModel model = device.Model;
                Adapter.ConnectTalker(model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, device.CommSessionData.CurrentBaudRate, model.StopBits);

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
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            if(valuesForWriting.VM.IsValid)
            PreparePendingOperation(DeviceOperationType.TVM_S, device.VM.Value!= valuesForWriting.VM.Value);
            if (valuesForWriting.VB.IsValid)
                PreparePendingOperation(DeviceOperationType.TVB_S, device.VB.Value != valuesForWriting.VB.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
