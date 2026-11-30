using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21Talker : IDeviceTalker<IEC21DeviceField, IEC21Settings>
    {
        private PhysicalLayer _physicalLayer;
        private IEC21Layer _iec21Layer;

        public IEC21Talker(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            _physicalLayer = new PhysicalLayer(physicalConnectionCreator);
            _iec21Layer = new IEC21Layer();
        }

        public ITaskResult<ConnectionStatus> Connect(IEC21Settings settings, IDevice device)
        {
            using (IEC21ConnectAndIdentifyTask tConnect = new IEC21ConnectAndIdentifyTask(_physicalLayer, _iec21Layer, settings, device))
            {
                ITaskResult<ConnectionStatus> result;
                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    var arConnect = tConnect.Begin(null, settings.OverallTimeout);
                    result = tConnect.End(arConnect);
                }
                else
                    result = new Common.Apm.TaskResult<ConnectionStatus>(ConnectionStatus.Connected, false, null);

                return result;
            }
        }

        public ITaskResult<IEC21DeviceField[]> Read(IEC21Settings settings, IDevice device, params IEC21DeviceField[] attributes)
        {
            using (IEC21ReadTask tRead = new IEC21ReadTask(_iec21Layer.Connection, attributes))
            {
                var arRead = tRead.Begin(null, settings.OverallTimeout);
                var result = tRead.End(arRead);
                return result;
            }
        }

        public virtual ITaskResult<IEC21DeviceField[]> Write(IEC21Settings settings, IDevice device, params IEC21DeviceField[] attributes)
        {
            using (IEC21WriteTask tWrite = new IEC21WriteTask(_iec21Layer.Connection, attributes))
            {
                var arWrite = tWrite.Begin(null, settings.OverallTimeout);
                var result = tWrite.End(arWrite);
                return result;
            }
        }

        public void Disconnect(IEC21Settings settings, IDevice device)
        {
            try
            {
                if (!settings.With(x => x.KeepConnectionOpened))
                    _iec21Layer.Disconnect(settings);
            }
            finally
            {
                if (!settings.With(x => x.KeepPhysicalLayerOpened))
                    _physicalLayer.Disconnect(settings);
            }
        }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public bool IsProtocolLayerConnected { get { return _iec21Layer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                try
                {
                    _iec21Layer.Dispose();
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