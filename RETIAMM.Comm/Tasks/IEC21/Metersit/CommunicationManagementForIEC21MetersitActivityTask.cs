using RETIAMM.Comm.IEC21;
using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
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
    public class CommunicationManagementForIEC21MetersitActivityTask : DeviceActivityTaskBaseForIEC21<Exception>
    {
        public CommunicationManagementForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

            PreparePendingOperation(DeviceOperationType.PS1_S, valuesForWriting.AwakeningTime1.Value != device.AwakeningTime1.Value);
            PreparePendingOperation(DeviceOperationType.CAL_S, valuesForWriting.AwakeningTime1.Value != device.AwakeningTime1.Value);
            PreparePendingOperation(DeviceOperationType.CHP_S, valuesForWriting.PhysicalChannelInformationPlan.Value != device.PhysicalChannelInformationPlan.Value);

            bool isReadingRfMode = device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode);
            bool isWritingRfMode = valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode);

            PreparePendingOperation(DeviceOperationType.MRF_A, !device.PM1NetworkStatus.IsValid || (isReadingRfMode != isWritingRfMode));
            PreparePendingOperation(DeviceOperationType.CAS_S, !device.SACCommunicationEnabled.IsValid || (valuesForWriting.SACCommunicationEnabled.Value != device.SACCommunicationEnabled.Value));
            PreparePendingOperation(DeviceOperationType.APN_S, true);
            PreparePendingOperation(DeviceOperationType.PPP_S, true);
            PreparePendingOperation(DeviceOperationType.SAC_S, true);
            PreparePendingOperation(DeviceOperationType.PIN_S, true);
            valuesForWriting.LocalTime.SetValue(DateTime.Now);
            PreparePendingOperation(DeviceOperationType.APG_A, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
