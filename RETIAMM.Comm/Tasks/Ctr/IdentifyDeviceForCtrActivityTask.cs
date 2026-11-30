using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Comm.Ctr;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class IdentifyDeviceForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        private const int IdentificationTimeout = 2000;

        public IdentifyDeviceForCtrActivityTask(CtrDeviceAdapter adapter)
            : base(adapter, null)
        {
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                PerformIdentification(this, Adapter, asyncResult);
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
            //nothing to do here
        }

        public static void PerformIdentification(DeviceActivityTaskBaseForCtr<Exception> task,
                                                            CtrDeviceAdapter adapter,
                                                            IAsyncResult<Exception> asyncResult)
        {
            if (adapter.Device.Model.BaudRates.Any(x => x == adapter.Device.CommSessionData.CurrentBaudRate))
            {
                PerformIdentificationByBaudRate(task, adapter, adapter.Device.CommSessionData.CurrentBaudRate, asyncResult);
                return;
            }
            else
            {
                foreach (int baudRate in adapter.Device.Model.BaudRates)
                {
                    try
                    {
                        PerformIdentificationByBaudRate(task, adapter, baudRate, asyncResult);
                        return;
                    }
                    catch
                    {
                        continue;
                    }
                }

                throw new NoDeviceDetectedException();
            }
        }

        private static void PerformIdentificationByBaudRate(DeviceActivityTaskBaseForCtr<Exception> task,
                                                            CtrDeviceAdapter adapter,
                                                            int baudRate,
                                                            IAsyncResult<Exception> asyncResult)
        {
            if (!task.CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                throw new TaskCanceledException();

            var physicalSettings = new PhysicalConnectionSettings(() => baudRate, () => adapter.Device.Model.StopBits, () => adapter.Device.Model.Handshake);
            adapter.CurrentSettings = new CtrSettings(IdentificationTimeout, CtrSettings.DefaultRetries,
                                                            physicalSettings,
                                                            () => adapter.Device.Model.KeepConnectionOpened,
                                                            () => adapter.Device.Model.KeepPhysicalLayerOpened);
            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                ConnectionStatus cnnStatus = adapter.ConnectTalker();
                if (cnnStatus != ConnectionStatus.Connected)
                    throw new NoDeviceDetectedException();
            }

            adapter.Device.CommSessionData.CurrentBaudRate = baudRate;
            adapter.Device.Model.Attach(CtrOperationMapResolver.DoIt(adapter.Device.Model.Name));

            adapter.DisconnectTalker(adapter.CurrentSettings);

            asyncResult.SetAsCompleted(null, false);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}