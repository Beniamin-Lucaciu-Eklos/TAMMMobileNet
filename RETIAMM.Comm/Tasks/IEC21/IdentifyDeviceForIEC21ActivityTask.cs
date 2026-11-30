using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.IEC21;
using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Tasks.IEC21
{
    public class IdentifyDeviceForIEC21ActivityTask : DeviceActivityTaskBaseForIEC21<Exception>
    {
        private const int IdentificationTimeout = 1000;

        public IdentifyDeviceForIEC21ActivityTask(IEC21DeviceAdapter adapter)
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

                ConnectionStatus cnnStatus;

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    if (Adapter.Device.Model.Name == DeviceModelNames.CEWE_PROMETER)
                    {
                        cnnStatus = Adapter.ConnectTalker(IEC21Settings.DefaultTimeout, IEC21Settings.DefaultRetries, null,
                                                            IEC21Settings.DefaultCeweBaudRate, IEC21Settings.DefaultCeweStopBits, IEC21Settings.DefaultCeweHandshake);
                    }
                    else
                    {
                        cnnStatus = Adapter.ConnectTalker(IEC21Settings.DefaultTimeout, IEC21Settings.DefaultRetries, null,
                                                            IEC21Settings.DefaultMetersitBaudRate, IEC21Settings.DefaultMetersitStopBits, IEC21Settings.DefaultMetersitHandshake);
                    }
                }
                else
                {
                    switch (Adapter.Device.Model.Name)
                    {
                        case DeviceModelNames.METERSIT_DOMUSNEXT_GSM_IEC:
                            Adapter.Device.SerialNumber.SetValue(IEC21DeviceAdapter.LdnForMetersitGsmDemo);
                            Adapter.Device.MetrologicalFirmwareVersion.SetValue(IEC21DeviceAdapter.MetrologicalFirmwareForMetersitGsmDemo);
                            Adapter.Device.NonMetrologicalFirmwareVersion.SetValue(IEC21DeviceAdapter.NonMetrologicalFirmwareForMetersitGsmDemo);
                            break;

                        default:
                            throw new NotImplementedException("Demo for " + Adapter.Device.Model.Name + " not available");
                    }
                    cnnStatus = ConnectionStatus.Connected;
                }

                Adapter.Device.Model.Attach(IEC21OperationMapResolver.DoIt(Adapter.Device.Model.Name));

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
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}