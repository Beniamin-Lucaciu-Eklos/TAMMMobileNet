using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.Comm.Ctr;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class HistoricalDataDownloadForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        public HistoricalDataDownloadForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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
                PerformPendingSequenceOperations(Activity.CurrentSequence, true);

                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                    CtrDemoValuesStore.Instance.AcknowledgeReadingHistoricalData(Activity.Device, Activity.ValuesForWriting);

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

            if (valuesForWriting.IsMetrologicalLogToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DLM_G);

            if (valuesForWriting.IsTraceHourPressureToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DPH_G);

            if (valuesForWriting.IsTraceHourTempToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DTH_G);

            if (valuesForWriting.IsTraceHourNonConvertedFlowToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DQM_G);

            if (valuesForWriting.IsTraceHourConvertedFlowToBeDownloaded.Value)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DQB_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}