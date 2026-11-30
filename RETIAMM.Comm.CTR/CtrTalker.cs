using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Ctr
{
    public class CtrTalker : IDeviceTalker<CtrFieldBase, CtrSettings>
    {
        private PhysicalLayer _physicalLayer;

        public CtrTalker(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            _physicalLayer = new PhysicalLayer(physicalConnectionCreator);
        }

        public ITaskResult<ConnectionStatus> Connect(CtrSettings settings, IDevice device)
        {
            using (CtrConnectAndIdentifyTask tConnect = new CtrConnectAndIdentifyTask(_physicalLayer, settings, device))
            {
                ITaskResult<ConnectionStatus> result;
                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    var arConnect = tConnect.Begin(null, settings.OverallTimeout);
                    result = tConnect.End(arConnect);
                }
                else
                    result = new TaskResult<ConnectionStatus>(Contracts.Comm.Layers.ConnectionStatus.Connected, false, null);

                IsProtocolLayerConnected = result.Outcome == ConnectionStatus.Connected;
                return result;
            }
        }

        public ITaskResult<CtrFieldBase[]> Read(CtrSettings settings, IDevice device, params CtrFieldBase[] properties)
        {
            using (CtrReadTask tRead = new CtrReadTask(_physicalLayer, properties, settings, device))
            {
                var arRead = tRead.Begin(null, settings.OverallTimeout);
                var result = tRead.End(arRead);
                return result;
            }
        }

        public virtual ITaskResult<CtrFieldBase[]> Write(CtrSettings settings, IDevice device, params CtrFieldBase[] properties)
        {
            using (CtrWriteTask tWrite = new CtrWriteTask(_physicalLayer, properties, settings, device))
            {
                var arWrite = tWrite.Begin(null, settings.OverallTimeout);
                var result = tWrite.End(arWrite);
                return result;
            }
        }

        public void Disconnect(CtrSettings settings, IDevice device)
        {
            try
            {
                if (!settings.With(x => x.KeepConnectionOpened))
                    IsProtocolLayerConnected = false;
            }
            finally
            {
                if (!settings.With(x => x.KeepPhysicalLayerOpened))
                    _physicalLayer.Disconnect(settings);
            }
        }

        public bool IsProtocolLayerConnected { get; private set; }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                IsProtocolLayerConnected = false;
                _physicalLayer.Dispose();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
            }
        }
    }
}