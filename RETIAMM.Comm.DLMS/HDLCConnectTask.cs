using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Attributes;
using RETIAMM.Comm.Dlms.Methods;
using TSM;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Dlms
{
    public class HDLCConnectTask : TaskBase<ConnectionStatus>
    {
        private PhysicalLayer _physicalLayer;
        private HDLCLayer _hdlcLayer;
        private HDLCSettings _settings;

        public HDLCConnectTask(PhysicalLayer physicalLayer, HDLCLayer hdlcLayer, HDLCSettings settings)
        {
            _physicalLayer = physicalLayer;
            _hdlcLayer = hdlcLayer;
            _settings = settings;
        }

        protected override void OnStartTask(IAsyncResult<ConnectionStatus> asyncResult)
        {
            try
            {
                Disconnect(_settings);
                _physicalLayer.Connect(_settings, null);

                switch (_settings.AssociationType)
                {
                    case DeviceAssociationType.Management:
                    case DeviceAssociationType.InstallerMaintainer:
                    case DeviceAssociationType.Public:
                        ConnectHDLC(_settings, _physicalLayer);
                        break;

                    default:
                        throw new ArgumentException("DeviceAssociationType");
                }
                asyncResult.SetAsCompleted(ConnectionStatus.Connected, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Disconnect(null);
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void ConnectHDLC(HDLCSettings settings, ILowerLayer lowerLayer)
        {
            try
            {
                _hdlcLayer.Connect(settings, lowerLayer);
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

        private void Disconnect(HDLCSettings settings)
        {
            _hdlcLayer.Disconnect(settings);
            _physicalLayer.Disconnect(settings);
        }

        protected override ConnectionStatus DefaultResult { get { return ConnectionStatus.Disconnected; } }
    }
}