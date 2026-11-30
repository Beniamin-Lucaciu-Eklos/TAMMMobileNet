using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Enigma
{
    public class EnigmaDeviceAdapter : DeviceAdapterBase<EnigmaFieldBase, EnigmaSettings>
    {
        public EnigmaDeviceAdapter(IDevice device, IPhysicalConnectionCreator physicalConnectionCreator, IAMMServiceProxy svcAMM)
            : base(device, physicalConnectionCreator, svcAMM)
        {
            Initialize();
        }

        protected void Initialize()
        {
            Talker = new EnigmaTalker(PhysicalConnectionCreator);
            var physicalSettings = new PhysicalConnectionSettings(() => EnigmaSettings.DefaultBaudRate, () => EnigmaSettings.DefaultStopBits, () => Device.With(x => x.Model).With(x => x.Handshake));
            CurrentSettings = new EnigmaSettings(EnigmaSettings.DefaultTimeout, EnigmaSettings.DefaultRetries,
                                                    physicalSettings,
                                                    () => Device.With(x => x.Model).With(x => x.KeepConnectionOpened),
                                                    () => Device.With(x => x.Model).With(x => x.KeepPhysicalLayerOpened));
        }

        public override PROTValues Protocol { get { return PROTValues.ENIGMA; } }

        public EnigmaTalker Talker { get; protected set; }

        public ConnectionStatus ConnectTalker()
        {
            return ConnectTalker(EnigmaSettings.DefaultTimeout, EnigmaSettings.DefaultRetries, null);
        }

        public ConnectionStatus ConnectTalker(int timeout, int retries, int? overallTimeout)
        {
            var physicalSettings = new PhysicalConnectionSettings(() => EnigmaSettings.DefaultBaudRate, () => EnigmaSettings.DefaultStopBits, () => Device.With(x => x.Model).With(x => x.Handshake));
            CurrentSettings = new EnigmaSettings(timeout, retries,
                                                    physicalSettings,
                                                    () => Device.With(x => x.Model).With(x => x.KeepConnectionOpened),
                                                    () => Device.With(x => x.Model).With(x => x.KeepPhysicalLayerOpened));
            CurrentSettings.OverallTimeout = overallTimeout;
            ITaskResult<ConnectionStatus> connectResult = Talker.Connect(CurrentSettings, Device);

            if (connectResult.Canceled)
                throw new TaskExecutionCanceledException();

            if (connectResult.Exception != null)
                throw connectResult.Exception;

            return connectResult.Outcome;
        }

        public override void DisconnectTalker(EnigmaSettings settings)
        {
            Talker.Disconnect(settings, null);
        }

        public override void Dispose()
        {
            try
            {
                var physicalSettings = new PhysicalConnectionSettings(() => EnigmaSettings.DefaultBaudRate, () => EnigmaSettings.DefaultStopBits, () => Device.With(x => x.Model).With(x => x.Handshake));
                EnigmaSettings settings = new EnigmaSettings(0, 0, physicalSettings, () => false, () => false);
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