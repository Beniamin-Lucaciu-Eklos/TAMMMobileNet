using RETIAMM.Comm.Enigma;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Tasks.Enigma.DroneKompact
{
    public class RealTimeForDroneKompactActivityTask : DeviceActivityTaskBaseForEnigma<Exception>
    {
        private SequenceModelParam _sequenceID;

        public RealTimeForDroneKompactActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            _sequenceID = activity.CurrentSequence.ID;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                _structuresExecution.Clear();

                IsProgressIndeterminate = true;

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
            switch (_sequenceID)
            {
                case SequenceModelParam.SEQUENCE_READ_CONFIG_PLUS_CHANNELS:
                    PreparePendingOperationsForChannelsConfiguration();
                    Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K62_G);
                    break;

                default:
                    Activity.CurrentSequence.AddIfSupported(DeviceOperationType.K62_G);
                    break;
            }
        }

        private void PreparePendingOperationsForChannelsConfiguration()
        {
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
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
