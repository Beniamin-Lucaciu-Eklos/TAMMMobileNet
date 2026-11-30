using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms
{
    public class HDLCTalker : IDeviceTalker<HDLCRawField, HDLCSettings>
    {
        private PhysicalLayer _physicalLayer;
        private HDLCLayer _hdlcLayer;

        public HDLCTalker(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            _physicalLayer = new PhysicalLayer(physicalConnectionCreator);
            _hdlcLayer = new HDLCLayer();
        }

        public ITaskResult<ConnectionStatus> Connect(HDLCSettings settings, IDevice device)
        {
            using (HDLCConnectTask tConnect = new HDLCConnectTask(_physicalLayer, _hdlcLayer, settings))
            {
                ITaskResult<ConnectionStatus> result;
                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                    result = tConnect.ExecuteSync();
                else
                    result = new TaskResult<ConnectionStatus>(Contracts.Comm.Layers.ConnectionStatus.Connected, false, null);

                return result;
            }
        }

        public ITaskResult<HDLCRawField[]> Read(HDLCSettings settings, IDevice device, params HDLCRawField[] properties)
        {
            throw new NotSupportedException();
        }

        public virtual ITaskResult<HDLCRawField[]> Write(HDLCSettings settings, IDevice device, params HDLCRawField[] properties)
        {
            using (HDLCWriteTask tWrite = new HDLCWriteTask(_hdlcLayer.Connection, _hdlcLayer.Settings, properties))
            {
                ITaskResult<HDLCRawField[]> result = tWrite.ExecuteSync();
                return result;
            }
        }

        public void Disconnect(HDLCSettings settings, IDevice device)
        {
            try
            {
                if (!settings.With(x => x.KeepConnectionOpened))
                    _hdlcLayer.Disconnect(settings);
            }
            finally
            {
                if (!settings.With(x => x.KeepPhysicalLayerOpened))
                    _physicalLayer.Disconnect(settings);
            }
        }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public bool IsProtocolLayerConnected { get { return _hdlcLayer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                try
                {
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
