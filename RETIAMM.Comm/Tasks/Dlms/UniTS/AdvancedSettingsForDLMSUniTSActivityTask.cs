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
using RETIAMM.Comm.Tasks.Dlms;
using RETIAMM.Comm.Dlms;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Dlms.Layers;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class AdvancedSettingsForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public AdvancedSettingsForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                Adapter.ConnectTalkerWithIdentity(false, null);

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
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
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

            bool isNeeded;

            isNeeded = valuesForWriting.Status.Value != device.Status.Value;
            PreparePendingOperation(DeviceOperationType.CST_A, isNeeded);

            if (valuesForWriting.PM1NetworkStatus.IsValid)
            {
                isNeeded = valuesForWriting.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.Orfano))
                            != device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.Orfano));

                PreparePendingOperation(DeviceOperationType.MCO_A, isNeeded);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
