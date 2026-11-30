using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using System;
using System.IO.Ports;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class IdentifyDeviceForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public IdentifyDeviceForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter)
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
                var identityData = Adapter.CurrentSettings.IdentityData;

                Adapter.ConnectTalker();

                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    DLMSDemoValuesStore.Instance.SetupIdentityValues(identityData.ModelName);
                    identityData.Ldn.SetValue(DLMSDemoValuesStore.Instance.Values.SerialNumber.Value);
                    identityData.MeteringPointID.SetValue(DLMSDemoValuesStore.Instance.Values.MeteringPointID.Value);
                }

                uint imFrameCounter = identityData.IsIMFrameCounterSupported ? identityData.IMFrameCounter.Value : 1;
                uint mgoFrameCounter = identityData.IsMgoFrameCounterSupported ? identityData.MgoFrameCounter.Value : 1;
                string meteringPointID = identityData.IsMeteringPointIDSupported ? identityData.MeteringPointID.Value : null;
                string deviceID = identityData.IsDeviceIDSupported ? identityData.DeviceID.Value : null;

                Adapter.Device.SerialNumber.SetValue(identityData.Ldn.Value);
                Adapter.Device.IMFrameCounter.SetValue(imFrameCounter);
                Adapter.Device.MGFrameCounter.SetValue(mgoFrameCounter);
                Adapter.Device.MeteringPointID.SetValue(meteringPointID);
                Adapter.Device.DeviceID.SetValue(deviceID);
                Adapter.Device.Model.Attach(DLMSOperationMapResolver.DoIt(Adapter.Device.Model.Name));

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

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
