using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using System;
using System.IO.Ports;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class PingDeviceForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private const int DefaultPingDurationMsecs = 5000;

        public PingDeviceForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter)
            : base(adapter, null)
        {
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                var physicalSettings = new PhysicalConnectionSettings(() => Adapter.GetModelBaudRate(), () => DLMSSettings.DefaultStopBits, () => Handshake.None);
                Adapter.CurrentSettings = new DLMSSettings(Adapter.Device, DeviceAssociationType.Public,
                                                            DLMSSettings.DefaultTimeoutMsecs, DLMSSettings.DefaultRetries,
                                                            physicalSettings,
                                                            false,
                                                            null);
                Adapter.CurrentSettings.OmitQueryPublicInfo = true;
                Adapter.CurrentSettings.OverallTimeout = DefaultPingDurationMsecs;

                Adapter.ConnectTalker();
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
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return null; } }
    }
}
