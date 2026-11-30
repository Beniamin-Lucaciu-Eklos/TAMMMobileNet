using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;

namespace RETIAMM.Comm.Enigma
{
    public class EnigmaTalker : IDeviceTalker<EnigmaFieldBase, EnigmaSettings>
    {
        private PhysicalLayer _physicalLayer;
        private EnigmaLayer _enigmaLayer;

        public EnigmaTalker(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            _physicalLayer = new PhysicalLayer(physicalConnectionCreator);
            _enigmaLayer = new EnigmaLayer();
        }

        public ITaskResult<ConnectionStatus> Connect(EnigmaSettings settings, IDevice device)
        {
            using (EnigmaConnectAndIdentifyTask tConnect = new EnigmaConnectAndIdentifyTask(_physicalLayer, _enigmaLayer, settings, device))
            {
                var arConnect = tConnect.Begin(null, settings.OverallTimeout);
                ITaskResult<ConnectionStatus> result = tConnect.End(arConnect);
                return result;
            }
        }

        public ITaskResult<EnigmaFieldBase[]> Read(EnigmaSettings settings, IDevice device, params EnigmaFieldBase[] attributes)
        {
            using (EnigmaReadTask tRead = new EnigmaReadTask(_enigmaLayer.Connection, attributes))
            {
                var arRead = tRead.Begin(null, settings.OverallTimeout);
                var result = tRead.End(arRead);
                return result;
            }
        }

        public virtual ITaskResult<EnigmaFieldBase[]> Write(EnigmaSettings settings, IDevice device, params EnigmaFieldBase[] attributes)
        {
            using (EnigmaWriteTask tWrite = new EnigmaWriteTask(_enigmaLayer.Connection, attributes))
            {
                var arWrite = tWrite.Begin(null, settings.OverallTimeout);
                var result = tWrite.End(arWrite);
                return result;
            }
        }

        public void Disconnect(EnigmaSettings settings, IDevice device)
        {
            try
            {
                if (!settings.With(x => x.KeepConnectionOpened))
                    _enigmaLayer.Disconnect(settings);
            }
            finally
            {
                if (!settings.With(x => x.KeepPhysicalLayerOpened))
                    _physicalLayer.Disconnect(settings);
            }
        }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public bool IsProtocolLayerConnected { get { return _enigmaLayer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                try
                {
                    _enigmaLayer.Dispose();
                }
                finally
                {
                    _physicalLayer.Dispose();
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}