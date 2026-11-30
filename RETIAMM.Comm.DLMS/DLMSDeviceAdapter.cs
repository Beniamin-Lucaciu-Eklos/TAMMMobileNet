using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Services;
using System.IO.Ports;
using System.Linq;

namespace RETIAMM.Comm.Dlms
{
    public class DLMSDeviceAdapter : DeviceAdapterBase<DLMSFieldBase, DLMSSettings>
    {
        //public const string LdnForDemo = "FIOR034115007491";
        public const string LdnForSamgasGsmDemo = "SMGR034115006647";
        public const string LdnForSamgas169Demo = "SMGR034015003270";
        public const string LdnForSamgasNBIOTDemo = "SMGB034717999270";
        public const string LdnForItronCellDemo = "ITGG034200160271";
        public const string LdnForItronRF1sVGDemo = "ITGF030203031551";
        public const string LdnForLANDISGYR169Demo = "LGB0301002000016";
        public const string LdnForDigicomGatewayDemo = "DGCR030100000016";
        public const string LdnForTiesseGatewayDemo = "GWTR030100000016";
        public const string LdnForTERRANOVA169Demo = "TNVR030100000016";
        public const string LdnForTERRANOVAGatewayDemo = "TNVR030100000016";
        public const string LdnForMenoWattGatewayDemo = "MNW0301002000016";
        public const string MeteringPointIDForDemo = "12345678901234";
        public const string DeviceIDForJanz3801Demo = "C3801R4LRFPLC000001";
        public const string LdnForJanz3801Demo = "JCE1R4LRFPLC0001";
        public const string LdnForSiconiaNBIoTDemo = "MITB034117999270";

        public DLMSDeviceAdapter(IDevice device, IPhysicalConnectionCreator physicalConnectionCreator, IAMMServiceProxy svcAMM)
            : base(device, physicalConnectionCreator, svcAMM)
        {
            Initialize();
        }

        protected void Initialize()
        {
            Talker = new DLMSTalker(PhysicalConnectionCreator);
        }

        public override PROTValues Protocol { get { return PROTValues.DLMS; } }

        public DLMSTalker Talker { get; protected set; }


        public int GetModelBaudRate()
        {
            int baudRate = Device.Model.BaudRates != null && Device.Model.BaudRates.Length > 0
                            ? Device.Model.BaudRates.First()
                            : HDLCSettings.DefaultBaudRate;
            return baudRate;
        }

        public ConnectionStatus ConnectTalkerWithIdentity(bool omitQueryPublicInfo, int? overallTimeout)
        {
            DeviceAssociationType associationType;

            switch (Device.Model.ProtocolVersion)
            {
                case ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS:
                case ProtocolVersions.DLMS_LLSCP_JANZ:
                case ProtocolVersions.DLMS_UNITS_MG_SICONIA:
                    associationType = DeviceAssociationType.Management;
                    break;

                default:
                    associationType = DeviceAssociationType.InstallerMaintainer;
                    break;
            }

            return ConnectTalkerWithIdentity(associationType, omitQueryPublicInfo, overallTimeout);
        }

        public ConnectionStatus ConnectTalkerWithIdentity(DeviceAssociationType associationType, bool omitQueryPublicInfo,
                                                            int? overallTimeout)
        {
            return ConnectTalkerWithIdentity(associationType, DLMSSettings.DefaultTimeoutMsecs, DLMSSettings.DefaultRetries, omitQueryPublicInfo, overallTimeout);
        }

        public ConnectionStatus ConnectTalkerWithIdentity(DeviceAssociationType associationType, StopBits stopBits,
                                                            bool omitQueryPublicInfo, bool avoidPacketSegmentation, int? overallTimeout)
        {
            return ConnectTalkerWithIdentity(associationType, DLMSSettings.DefaultTimeoutMsecs, DLMSSettings.DefaultRetries, stopBits, omitQueryPublicInfo, avoidPacketSegmentation, overallTimeout);
        }

        public ConnectionStatus ConnectTalkerWithIdentity(DeviceAssociationType associationType, int timeout, int retries,
                                                            bool omitQueryPublicInfo, int? overallTimeout)
        {
            return ConnectTalkerWithIdentity(associationType, timeout, retries, DLMSSettings.DefaultStopBits, omitQueryPublicInfo, false, overallTimeout);
        }

        public ConnectionStatus ConnectTalkerWithIdentity(DeviceAssociationType associationType, int timeout, int retries, StopBits stopBits,
                                                            bool omitQueryPublicInfo, bool avoidPacketSegmentation, int? overallTimeout)
        {
            string key = associationType == DeviceAssociationType.Management
                            || associationType == DeviceAssociationType.FirmwareUpdate
                            ? Device.Keys.KEYC : Device.Keys.KEYT;

            return ConnectTalkerWithIdentity(associationType, key, timeout, retries, stopBits, omitQueryPublicInfo, avoidPacketSegmentation, overallTimeout);
        }

        public ConnectionStatus ConnectTalkerWithIdentity(DeviceAssociationType associationType, string key, int timeout, int retries, StopBits stopBits,
                                                          bool omitQueryPublicInfo, bool avoidPacketSegmentation, int? overallTimeout)
        {
            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                PhysicalConnectionSettings physicalSettings = new PhysicalConnectionSettings(() => GetModelBaudRate(), () => stopBits, () => Device.Model.Handshake);
                CurrentSettings = new DLMSSettings(Device, associationType, timeout, retries, physicalSettings, avoidPacketSegmentation, key.HexStringToByteArray());
                CurrentSettings.IdentityData.Ldn.SetValue(Device.SerialNumber.Value);

                if (CurrentSettings.IdentityData.IsIMFrameCounterSupported)
                    CurrentSettings.IdentityData.IMFrameCounter.SetValue(Device.IMFrameCounter.Value);

                if (CurrentSettings.IdentityData.IsMgoFrameCounterSupported)
                    CurrentSettings.IdentityData.MgoFrameCounter.SetValue(Device.MGFrameCounter.Value);

                if (CurrentSettings.IdentityData.IsMeteringPointIDSupported)
                    CurrentSettings.IdentityData.MeteringPointID.SetValue(Device.MeteringPointID.Value);
                if (CurrentSettings.IdentityData.IsDeviceIDSupported)
                    CurrentSettings.IdentityData.DeviceID.SetValue(Device.DeviceID.Value);

                CurrentSettings.OmitQueryPublicInfo = omitQueryPublicInfo;
                CurrentSettings.OverallTimeout = overallTimeout;

                ConnectionStatus status = ConnectTalker();
                if (status == ConnectionStatus.Connected)
                {
                    Device.IMFrameCounter.SetValue(CurrentSettings.IdentityData.IsIMFrameCounterSupported
                                                    ? CurrentSettings.IdentityData.IMFrameCounter.Value
                                                    : 1);

                    Device.MGFrameCounter.SetValue(CurrentSettings.IdentityData.IsMgoFrameCounterSupported
                                                    ? CurrentSettings.IdentityData.MgoFrameCounter.Value
                                                    : 1);
                }
                return status;
            }
            else
                return ConnectionStatus.Connected;
        }

        public ConnectionStatus ConnectTalker()
        {
            ITaskResult<ConnectionStatus> connectResult = Talker.Connect(CurrentSettings, Device);

            if (connectResult.Canceled)
                throw new TaskExecutionCanceledException();

            if (connectResult.Exception != null)
                throw connectResult.Exception;

            return connectResult.Outcome;
        }

        public override void DisconnectTalker(DLMSSettings settings)
        {
            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                Talker.Disconnect(settings, null);
        }

        public string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, DLMSFieldBase taskProperty, IDeviceValues values)
        {
            string detailedDescription = null;
            return detailedDescription;
        }

        public override void Dispose()
        {
            try
            {
                var physicalSettings = new PhysicalConnectionSettings(() => GetModelBaudRate(), () => DLMSSettings.DefaultStopBits, () => DLMSSettings.DefaultHandshake);
                var settings = new DLMSSettings(Device, DeviceAssociationType.Public, 0, 0, physicalSettings, false, null);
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
