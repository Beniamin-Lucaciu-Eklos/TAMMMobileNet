using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm;
using RETIAMM.Common.Comm.Layers;
using System.IO.Ports;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using System.Threading;

namespace RETIAMM.Comm.Dlms
{
    public class DLMSTalker : IDeviceTalker<DLMSFieldBase, DLMSSettings>
    {
        private HDLCLayer _hdlcLayer;
        private DLMSLayer _dlmsLayer;
        private PhysicalLayer _physicalLayer;

        public DLMSTalker(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            _physicalLayer = new PhysicalLayer(physicalConnectionCreator);
            _hdlcLayer = new HDLCLayer();
            _dlmsLayer = new DLMSLayer();
        }

        public ITaskResult<ConnectionStatus> Connect(DLMSSettings settings, IDevice device)
        {
            ITaskResult<ConnectionStatus> result;

            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                using (DLMSConnectAndIdentifyTask tConnect = new DLMSConnectAndIdentifyTask(_physicalLayer, _hdlcLayer, _dlmsLayer, settings, device))
                {
                    var arConnect = tConnect.Begin(null, settings.OverallTimeout);
                    result = tConnect.End(arConnect);
                }
            }
            else
            {
                Thread.Sleep(1500);
                result = new TaskResult<ConnectionStatus>(Contracts.Comm.Layers.ConnectionStatus.Connected, false, null);
            }

            return result;
        }

        public ITaskResult<DLMSFieldBase[]> Read(DLMSSettings settings, IDevice device, params DLMSFieldBase[] properties)
        {
            using (DLMSReadTask tRead = new DLMSReadTask(_dlmsLayer.Connection, properties))
            {
                var arRead = tRead.Begin(null, settings.OverallTimeout);
                var result = tRead.End(arRead);
                return result;
            }
        }

        public virtual ITaskResult<DLMSFieldBase[]> Write(DLMSSettings settings, IDevice device, params DLMSFieldBase[] properties)
        {
            using (DLMSWriteTask tWrite = new DLMSWriteTask(_dlmsLayer.Connection, properties))
            {
                var arWrite = tWrite.Begin(null, settings.OverallTimeout);
                var result = tWrite.End(arWrite);
                return result;
            }
        }

        public void Disconnect(DLMSSettings settings, IDevice device)
        {
            try
            {
                if (!settings.With(x => x.KeepConnectionOpened))
                {
                    _dlmsLayer.Disconnect(settings);
                    _hdlcLayer.Disconnect(settings);
                }
            }
            finally
            {
                if (!settings.With(x => x.KeepPhysicalLayerOpened))
                    _physicalLayer.Disconnect(settings);
            }
        }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public bool IsProtocolLayerConnected { get { return _dlmsLayer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                try
                {
                    _dlmsLayer.Dispose();
                    _hdlcLayer.Dispose();
                }
                finally
                {
                    _physicalLayer.Dispose();
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
            }
        }
    }
}