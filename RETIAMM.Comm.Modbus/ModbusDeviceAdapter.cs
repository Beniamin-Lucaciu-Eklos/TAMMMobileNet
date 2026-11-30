using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Devices;
using System.IO.Ports;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Services;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using TSM;

namespace RETIAMM.Comm.Modbus
{
    public class ModbusDeviceAdapter : DeviceAdapterBase<ModbusFieldBase, ModbusSettings>
    {
        public const int DefaultTimeout = 15000;
        public const int DefaultRetries = 3;
        public const int DefaultBaudRate = 9600;
        public const StopBits DefaultStopBits = StopBits.One;
        public const Handshake DefaultHandshake = Handshake.None;
        public const ModBus.Mode DefaultModbusMode = ModBus.Mode.ASCII;

        public ModbusDeviceAdapter(IDevice device, IPhysicalConnectionCreator physicalConnectionCreator, IAMMServiceProxy svcAMM)
            : base(device, physicalConnectionCreator, svcAMM)
        {
            Initialize();
        }

        protected void Initialize()
        {
            Talker = new ModbusTalker(PhysicalConnectionCreator);
            var physicalSettings = new PhysicalConnectionSettings(() => DefaultBaudRate, () => DefaultStopBits, () => DefaultHandshake);
            CurrentSettings = new ModbusSettings(Device, DefaultModbusMode, DefaultTimeout, DefaultRetries, physicalSettings, Device.Keys.KEYT, 0,
                                                    () => Device.Model.KeepConnectionOpened,
                                                    () => Device.Model.KeepPhysicalLayerOpened);
        }

        public override PROTValues Protocol { get { return PROTValues.MODBUS; } }

        public ModbusTalker Talker { get; protected set; }

        public ConnectionStatus ConnectTalker()
        {
            return ConnectTalker(CurrentSettings.ModbusMode, CurrentSettings.Key, null);
        }

        public ConnectionStatus ConnectTalker(ModBus.Mode mode)
        {
            return ConnectTalker(mode, CurrentSettings.Key, null);
        }

        public ConnectionStatus ConnectTalker(int? overallTimeout)
        {
            return ConnectTalker(CurrentSettings.ModbusMode, CurrentSettings.Key, overallTimeout);
        }

        public ConnectionStatus ConnectTalker(ModBus.Mode mode, string key, int? overallTimeout)
        {
            CurrentSettings.ModbusMode = mode;
            CurrentSettings.Key = key;
            CurrentSettings.OverallTimeout = overallTimeout;
            ITaskResult<ConnectionStatus> connectResult = Talker.Connect(CurrentSettings, Device);

            if (connectResult.Canceled)
                throw new RETIAMM.Common.Apm.TaskCanceledException();

            if (connectResult.Exception != null)
                throw connectResult.Exception;

            return connectResult.Outcome;
        }

        public override void DisconnectTalker(ModbusSettings settings)
        {
            Talker.Disconnect(settings, null);
        }

        public string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, ModbusFieldBase taskProperty, IDeviceValues values)
        {
            string detailedDescription = null;
            return detailedDescription;
        }

        public override void Dispose()
        {
            try
            {
                var physicalSettings = new PhysicalConnectionSettings(() => DefaultBaudRate, () => DefaultStopBits, () => DefaultHandshake);
                var settings = new ModbusSettings(Device, DefaultModbusMode, DefaultTimeout, DefaultRetries, physicalSettings, null, 0, () => false, () => false);
                DisconnectTalker(settings);
                Talker.Dispose();
            }
            catch
            {
                //intentionally empty
            }
        }
    }
}