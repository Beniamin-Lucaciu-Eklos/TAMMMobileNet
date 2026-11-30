using RETIAMM.Comm.IEC21;
using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.IEC21.Metersit
{
    public class AdvancedSettingsForIEC21MetersitActivityTask : DeviceActivityTaskBaseForIEC21<Exception>
    {
        public AdvancedSettingsForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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
                                        IEC21Settings.DefaultMetersitBaudRate, IEC21Settings.DefaultMetersitStopBits, IEC21Settings.DefaultMetersitHandshake);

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

            bool isNeeded = valuesForWriting.Status.Value != device.Status.Value;
            PreparePendingOperation(DeviceOperationType.CST_A, isNeeded);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
