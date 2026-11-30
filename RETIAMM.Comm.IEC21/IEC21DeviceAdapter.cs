using RETIAMM.Comm.IEC21.Layers;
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
using TSM.IEC21;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21DeviceAdapter : DeviceAdapterBase<IEC21DeviceField, IEC21Settings>
    {
        //public const string LdnForMetersitGsmDemo = "MTS034115006647";
        public const string LdnForMetersitGsmDemo = "30034156";
        public const string MetrologicalFirmwareForMetersitGsmDemo = "CL0162F5";
        public const string NonMetrologicalFirmwareForMetersitGsmDemo = "A192233A";

        public const string LdnForMetersit169Demo = "MTSR034015003270";

        public IEC21DeviceAdapter(IDevice device, IPhysicalConnectionCreator physicalConnectionCreator, IAMMServiceProxy svcAMM)
                : base(device, physicalConnectionCreator, svcAMM)
        {
            Initialize();
        }

        protected void Initialize()
        {
            Talker = new IEC21Talker(PhysicalConnectionCreator);
        }

        public override PROTValues Protocol { get { return PROTValues.IEC21; } }

        public IEC21Talker Talker { get; protected set; }

        public ConnectionStatus ConnectTalker(int timeout, int retries, int? overallTimeout, int baudRate, StopBits stopBits, Handshake handshake)
        {
            var physicalSettings = new PhysicalConnectionSettings(() => baudRate, () => stopBits, () => handshake);
            CurrentSettings = new IEC21Settings(timeout, retries,
                                            physicalSettings,
                                            () => Device.With(x => x.Model).With(x => x.KeepConnectionOpened),
                                            () => Device.With(x => x.Model).With(x => x.KeepPhysicalLayerOpened));
            CurrentSettings.OverallTimeout = overallTimeout;

            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                ITaskResult<ConnectionStatus> connectResult = Talker.Connect(CurrentSettings, Device);

                if (connectResult.Canceled)
                    throw new TaskExecutionCanceledException();

                if (connectResult.Exception != null)
                    throw connectResult.Exception;

                return connectResult.Outcome;
            }
            else
                return ConnectionStatus.Connected;
        }

        public override void DisconnectTalker(IEC21Settings settings)
        {
            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                Talker.Disconnect(settings, null);
        }

        public override void Dispose()
        {
            try
            {
                var physicalSettings = new PhysicalConnectionSettings(() => IEC21Settings.DefaultMetersitBaudRate,
                                                                        () => IEC21Settings.DefaultMetersitStopBits,
                                                                        () => IEC21Settings.DefaultMetersitHandshake);
                IEC21Settings settings = new IEC21Settings(0, 0, physicalSettings, () => false, () => false);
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