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
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Comm.Modbus;
using RETIAMM.Comm.Tasks.Modbus.FIO.MiniDL;

namespace RETIAMM.Comm.Tasks.Modbus.FIO.MiniEVCD
{
    public class VolumesAlignmentForMiniEVCDActivityTask : DeviceActivityTaskBaseForMiniDL<Exception>
    {
        public VolumesAlignmentForMiniEVCDActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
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
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<ModbusSettings>());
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

            bool vmSetNeeded = valuesForWriting.MiniDL.FlowComputer.VolumesVMSet.Value != device.VM.Value;

            PreparePendingOperation(DeviceOperationType.TVM_S, vmSetNeeded);
            if (vmSetNeeded)
                PreparePendingOperation(DeviceOperationType.TVM_G, true);

            PreparePendingOperation(DeviceOperationType.RVB_A, valuesForWriting.MiniDL.FlowComputer.VolumesClearVBNeeded.Value);
            PreparePendingOperation(DeviceOperationType.RVE_A, valuesForWriting.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
