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
using RETIAMM.Comm.Ctr;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Ctr.Layers;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class FirmwareUpdateForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        private IDeviceOperation _opeFW;

        public FirmwareUpdateForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

                PerformReadClockOperation();
                PreparePendingOperations();
                PerformPendingSequenceOperations();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    _opeFW.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));

                    Adapter.ConnectTalker(model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, device.CommSessionData.CurrentBaudRate, model.StopBits);

                    PerformReadDeviceStatusOperation();
                    PerformChangeDeviceStatusOperation();

                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    _opeFW.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }
                catch
                {
                    //intentionally empty
                }

                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<CtrSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(null, false);
            }
        }

        private void PerformReadClockOperation()
        {
            IDeviceOperation opeClock = CreateTemporarySequence().Add(DeviceOperationType.CLO_G);
            PerformOperation(opeClock);
        }

        protected override void PreparePendingOperations()
        {
            _opeFW = PreparePendingOperation(DeviceOperationType.FBT_T, true);
            _opeFW.IsMandatory = true;
        }

        private void PerformReadDeviceStatusOperation()
        {
            IDeviceOperation opeStatus = CreateTemporarySequence().Add(DeviceOperationType.STA_G);
            PerformOperation(opeStatus);
        }

        private void PerformChangeDeviceStatusOperation()
        {
            IDevice device = Activity.Device;
            if (device.Status.Value != DeviceStatus.Normal)
            {
                IDeviceValues valuesForWriting = Activity.ValuesForWriting;
                valuesForWriting.Status.SetValue(DeviceStatus.Normal);
                IDeviceOperation opeSetStatus = CreateTemporarySequence().Add(DeviceOperationType.SMN_A);
                PerformOperation(opeSetStatus);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
