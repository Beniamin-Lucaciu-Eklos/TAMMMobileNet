using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Modbus.Layers
{
    public class ModbusSettings : LayerSettingsBase
    {
        public const uint DefaultMaxPDU = 256;

        public ModbusSettings(IDeviceIdentity identity, ModBus.Mode modbusMode,
                                int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings,
                                string key, ModbusSlaves slave,
                                Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
            : this(identity, modbusMode, timeout, connectionRetries, physicalSettings, DefaultMaxPDU, key, slave,
                    keepConnectionOpened, keepPhysicalLayerOpened)
        {
        }

        public ModbusSettings(IDeviceIdentity identity, ModBus.Mode modbusMode,
                                int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings, uint maxPDU,
                                string key, ModbusSlaves slave,
                                Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
            : base(timeout, connectionRetries, physicalSettings, keepConnectionOpened, keepPhysicalLayerOpened)
        {
            Identity = identity;
            ModbusMode = modbusMode;
            MaxPDU = maxPDU;
            Key = key;
            Slave = slave;
        }

        public IDeviceIdentity Identity { get; protected set; }

        public ModBus.Mode ModbusMode { get; set; }

        public uint MaxPDU { get; protected set; }

        public string Key { get; set; }

        public ModbusSlaves Slave { get; set; }

        public uint LocalFrameCounter { get; set; }

        public override ModbusSettings ShallowCopy<ModbusSettings>()
        {
            ModbusSettings shallowCopy = (ModbusSettings)this.MemberwiseClone();
            return shallowCopy;
        }
    }
}