using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using System.IO.Ports;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Modbus
{
    public class ModbusTalker : IDeviceTalker<ModbusFieldBase, ModbusSettings>
    {
        private PhysicalLayer _physicalLayer;
        private ModbusLayer _modbusLayer;

        public ModbusTalker(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            _physicalLayer = new PhysicalLayer(physicalConnectionCreator);
            _modbusLayer = new ModbusLayer();
        }

        public ModBus.Connection Connection { get { return _modbusLayer.Connection; } }

        public ITaskResult<ConnectionStatus> Connect(ModbusSettings settings, IDevice device)
        {
            using (ModbusConnectAndIdentifyTask tConnect = new ModbusConnectAndIdentifyTask(_physicalLayer, _modbusLayer, settings, device))
            {
                var arConnect = tConnect.Begin(null, settings.OverallTimeout);
                ITaskResult<ConnectionStatus> result = tConnect.End(arConnect);
                return result;
            }
        }

        public ITaskResult<ModbusFieldBase[]> Read(ModbusSettings settings, IDevice device, params ModbusFieldBase[] properties)
        {
            using (ModbusReadTask tRead = new ModbusReadTask(device, _modbusLayer.Connection, properties))
            {
                var arRead = tRead.Begin(null, settings.OverallTimeout);
                var result = tRead.End(arRead);
                return result;
            }
        }

        public ITaskResult<ModbusFieldBase[]> Write(ModbusSettings settings, IDevice device, params ModbusFieldBase[] properties)
        {
            using (ModbusWriteTask tWrite = new ModbusWriteTask(device, _modbusLayer.Connection, properties))
            {
                var arWrite = tWrite.Begin(null, settings.OverallTimeout);
                var result = tWrite.End(arWrite);
                return result;
            }
        }

        public void Disconnect(ModbusSettings settings, IDevice device)
        {
            try
            {
                if (!settings.With(x => x.KeepConnectionOpened))
                    _modbusLayer.Disconnect(settings);
            }
            finally
            {
                if (!settings.With(x => x.KeepPhysicalLayerOpened))
                    _physicalLayer.Disconnect(settings);
            }
        }

        public bool IsPhysicalLayerConnected { get { return _physicalLayer.IsConnected; } }

        public bool IsProtocolLayerConnected { get { return _modbusLayer.IsConnected; } }

        public virtual void Dispose()
        {
            try
            {
                try
                {
                    _modbusLayer.Dispose();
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