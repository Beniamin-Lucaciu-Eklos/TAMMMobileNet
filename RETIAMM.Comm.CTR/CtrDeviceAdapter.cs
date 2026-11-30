using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
 using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Services;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    public class CtrDeviceAdapter : DeviceAdapterBase<CtrFieldBase, CtrSettings>
    {
        public static string WorkingFolder { get; set; }

        public CtrDeviceAdapter(IDevice device, IPhysicalConnectionCreator physicalConnectionCreator, IAMMServiceProxy svcAMM)
            : base(device, physicalConnectionCreator, svcAMM)
        {
            Initialize();
        }

        protected void Initialize()
        {
            Talker = new CtrTalker(PhysicalConnectionCreator);
        }

        public override PROTValues Protocol { get { return PROTValues.CTR; } }

        public CtrTalker Talker { get; protected set; }

        public ConnectionStatus ConnectTalker()
        {
            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                ITaskResult<ConnectionStatus> connectResult = Talker.Connect(CurrentSettings, Device);

                if (connectResult.Canceled)
                    throw new RETIAMM.Common.Apm.TaskCanceledException();

                if (connectResult.Exception != null)
                    throw connectResult.Exception;

                return connectResult.Outcome;
            }
            else
                return ConnectionStatus.Connected;
        }

        public ConnectionStatus ConnectTalker(string key, int timeout, int retries, int baudRate, StopBits stopBits)
        {
            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                PhysicalConnectionSettings physicalSettings = new PhysicalConnectionSettings(() => baudRate, () => stopBits, () => Device.With(x => x.Model).With(x => x.Handshake));
                CurrentSettings = new CtrSettings(timeout, retries, physicalSettings,
                                                     () => Device.With(x => x.Model).With(x => x.KeepConnectionOpened),
                                                     () => Device.With(x => x.Model).With(x => x.KeepPhysicalLayerOpened));
                ConnectionStatus status = ConnectTalker();
                return status;
            }
            else
                return ConnectionStatus.Connected;
        }

        public override void DisconnectTalker(CtrSettings settings)
        {
            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                Talker.Disconnect(settings, null);
        }

        public override void Dispose()
        {
            try
            {
                var physicalSettings = new PhysicalConnectionSettings(() => CtrSettings.DefaultBaudRate, () => CtrSettings.DefaultStopBits, () => CtrSettings.DefaultHandshake);
                CtrSettings settings = new CtrSettings(0, 0, physicalSettings, () => false, () => false);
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