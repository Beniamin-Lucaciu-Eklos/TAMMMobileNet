using RETIAMM.Comm.Modbus.Attributes.FIO;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Modbus
{
    public class ModbusConnectAndIdentifyTask : ConnectAndIdentifyDeviceTask<ModbusSettings>
    {
        private ModbusLayer _modbusLayer;

        public ModbusConnectAndIdentifyTask(PhysicalLayer physicalLayer, ModbusLayer modbusLayer, ModbusSettings settings, IDevice device)
            : base(physicalLayer, settings, device)
        {
            _modbusLayer = modbusLayer;
        }

        protected override void OnStartTask(IAsyncResult<ConnectionStatus> asyncResult)
        {
            try
            {
                Disconnect(Settings);
                PhysicalLayer.Connect(Settings, null);
                Connect(Settings, PhysicalLayer);

                asyncResult.SetAsCompleted(ConnectionStatus.Connected, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Disconnect(Settings.ForForcedDisconnection<ModbusSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void Connect(ModbusSettings settings, ILowerLayer lowerLayer)
        {
            try
            {
                _modbusLayer.Connect(settings, lowerLayer);

                switch (settings.Identity.Model.ProtocolVersion)
                {
                    default:
                        break;
                }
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

        private void Disconnect(ModbusSettings settings)
        {
            try
            {
                _modbusLayer.Disconnect(settings);
            }
            finally
            {
                PhysicalLayer.Disconnect(settings);
            }
        }
    }
}