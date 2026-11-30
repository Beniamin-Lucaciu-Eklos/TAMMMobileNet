using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using TSM;
using RETIAMM.Comm.Enigma.Attributes.EnigmaBase;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Enigma.Attributes.DroneKompact;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Enigma
{
    public class EnigmaConnectAndIdentifyTask : ConnectAndIdentifyDeviceTask<EnigmaSettings>
    {
        private EnigmaLayer _enigmaLayer;

        public EnigmaConnectAndIdentifyTask(PhysicalLayer physicalLayer, EnigmaLayer enigmaLayer, EnigmaSettings settings, IDevice device)
            : base(physicalLayer, settings, device)
        {
            _enigmaLayer = enigmaLayer;
        }

        protected override void OnStartTask(IAsyncResult<ConnectionStatus> asyncResult)
        {
            try
            {
                bool wasDisconnected = !_enigmaLayer.IsConnected;

                Disconnect(Settings);

                if (!PhysicalLayer.IsConnected)
                {
                    PhysicalLayer.Connect(Settings, null);

                    if (wasDisconnected && Settings.PhysicalSettings.GetHandshake() == Handshake.RequestToSend)
                    {
                        while (!PhysicalLayer.CtsHolding)
                            Thread.Sleep(500);
                    }
                }

                Connect(Settings, PhysicalLayer);

                Login();

                List<EnigmaFieldBase> attributesToRead = new List<EnigmaFieldBase>();

                AnagraficaDispositivoAttribute attrDemographics = new AnagraficaDispositivoAttribute(Device);
                attributesToRead.Add(attrDemographics);

                using (EnigmaReadTask tRead = new EnigmaReadTask(_enigmaLayer.Connection, attributesToRead.ToArray()))
                {
                    ITaskResult<EnigmaFieldBase[]> result = tRead.ExecuteSync();

                    if (result.Exception != null)
                        throw new NoDeviceDetectedException(result.Exception);

                    if (result.Outcome[0].HasValueException)
                        throw new NoDeviceDetectedException(result.Outcome[0].ValueException);
                }

                attrDemographics.AknowledgeReading(Device, null);

                asyncResult.SetAsCompleted(ConnectionStatus.Connected, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Disconnect(Settings.ForForcedDisconnection<EnigmaSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void Login()
        {
            LoginAttribute attrLogin = new LoginAttribute(Device);

            attrLogin.SetValue(LoginAttribute.Administrator, Device.Keys.PWD0);

            using (var tWrite = new EnigmaWriteTask(_enigmaLayer.Connection, attrLogin))
            {
                ITaskResult<EnigmaFieldBase[]> result = tWrite.ExecuteSync();

                if (result.Exception != null)
                    throw new DeviceAuthenticationFailException(result.Exception);

                if (result.Outcome[0].HasValueException)
                    throw new DeviceAuthenticationFailException(result.Outcome[0].ValueException);
            }
        }

        private void Connect(EnigmaSettings settings, ILowerLayer lowerLayer)
        {
            try
            {
                _enigmaLayer.Connect(settings, lowerLayer);
            }
            catch (TSMStabilizedException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (TimeoutException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void Disconnect(EnigmaSettings settings)
        {
            try
            {
                _enigmaLayer.Disconnect(settings);
            }
            finally
            {
                PhysicalLayer.Disconnect(settings);
            }
        }
    }
}
