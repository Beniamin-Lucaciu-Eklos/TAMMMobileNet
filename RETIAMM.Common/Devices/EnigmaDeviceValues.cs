using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public class EnigmaDeviceValues : IEnigmaDeviceValues
    {
        public EnigmaDeviceValues(IDeviceValues parent)
        {
            Initialize(parent);
        }

        private void Initialize(IDeviceValues parent)
        {
            RawReadAnagraficaDispositivo = parent.AddDeviceValue<object>("EnigmaRawReadAnagraficaDispositivo");
            RawReadModemConfiguration = parent.AddDeviceValue<object>("EnigmaRawReadModemConfiguration");

            Disco = parent.AddDeviceValue<EnigmaDisco>("EnigmaDisco");

            PrimaryGprsAddress = parent.AddDeviceValue<EnigmaGprsCommunication>("EnigmaPrimaryGprsAddress");
            PrimaryDataClientNumber = parent.AddDeviceValue<string>("EnigmaPrimaryDataClientNumber");
            SMSMainClientNumber = parent.AddDeviceValue<string>("EnigmaSMSMainClientNumber");
            SMSPostcardsClientNumber = parent.AddDeviceValue<string>("EnigmaSMSPostcardsClientNumber");
            SMSAlarmsClientNumber = parent.AddDeviceValue<string>("EnigmaSMSAlarmsClientNumber");

            GSMNetworkCouplingStrategy = parent.AddDeviceValue<EnigmaNetworkCouplingStrategy>("EnigmaGSMNetworkCouplingStrategy");

            IsResetModemPowerOnCurrentCount = parent.AddDeviceValue<bool>("EnigmaIsResetModemPowerOnCurrentCount");

            TelephoneOperatorsRoamingCodes = parent.AddDeviceValue<string>("EnigmaTelephoneOperatorsRoamingCodes");

            LastReadingOnChannel1 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel1");
            LastReadingOnChannel2 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel2");
            LastReadingOnChannel3 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel3");
            LastReadingOnChannel4 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel4");
            LastReadingOnChannel5 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel5");
            LastReadingOnChannel6 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel6");
            LastReadingOnChannel7 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel7");
            LastReadingOnChannel8 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel8");
            LastReadingOnChannel9 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel9");
            LastReadingOnChannel10 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel10");
            LastReadingOnChannel11 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel11");
            LastReadingOnChannel12 = parent.AddDeviceValue<float?>("EnigmaLastReadingOnChannel12");

            DeviceWorkingModeValue = parent.AddDeviceValue<EnigmaDeviceWorkingModeValues>("EnigmaDeviceWorkingModeValue");
            PowerSupplyModeValue = parent.AddDeviceValue<EnigmaPowerSupplyModeValues>("EnigmaPowerSupplyModeValue");

            RefreshInterval = parent.AddDeviceValue<EnigmaRefreshIntervals>("EnigmaRefreshInterval");

            Channel1Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel1Configuration");
            RawReadChannel1Configuration = parent.AddDeviceValue<object>("RawReadChannel1Configuration");
            Channel2Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel2Configuration");
            RawReadChannel2Configuration = parent.AddDeviceValue<object>("RawReadChannel2Configuration");
            Channel3Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel3Configuration");
            RawReadChannel3Configuration = parent.AddDeviceValue<object>("RawReadChannel3Configuration");
            Channel4Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel4Configuration");
            RawReadChannel4Configuration = parent.AddDeviceValue<object>("RawReadChannel4Configuration");
            Channel5Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel5Configuration");
            RawReadChannel5Configuration = parent.AddDeviceValue<object>("RawReadChannel5Configuration");
            Channel6Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel6Configuration");
            RawReadChannel6Configuration = parent.AddDeviceValue<object>("RawReadChannel6Configuration");
            Channel7Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel7Configuration");
            RawReadChannel7Configuration = parent.AddDeviceValue<object>("RawReadChannel7Configuration");
            Channel8Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel8Configuration");
            RawReadChannel8Configuration = parent.AddDeviceValue<object>("RawReadChannel8Configuration");
            Channel9Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel9Configuration");
            RawReadChannel9Configuration = parent.AddDeviceValue<object>("RawReadChannel9Configuration");
            Channel10Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel10Configuration");
            RawReadChannel10Configuration = parent.AddDeviceValue<object>("RawReadChannel10Configuration");
            Channel11Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel11Configuration");
            RawReadChannel11Configuration = parent.AddDeviceValue<object>("RawReadChannel11Configuration");
            Channel12Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>("Channel12Configuration");
            RawReadChannel12Configuration = parent.AddDeviceValue<object>("RawReadChannel12Configuration");

            PostCardReasonValue = parent.AddDeviceValue<EnigmaPostCardReasonValues>("EnigmaPostCardReasonValue");

            BatteryPercent = parent.AddDeviceValue<int?>("EnigmaQBatteryPercent");

            ModemStatus = parent.AddDeviceValue<EnigmaModemStatus>("ModemStatus");
            ModemConfigurationStatus = parent.AddDeviceValue<EnigmaModemConfigurationStatus>("ModemConfigurationStatus");

            AuthorityCode = parent.AddDeviceValue<string>("AuthorityCode");
            GeoPosition = parent.AddDeviceValue<GeoPosition>("GeoPosition");

            CustomerCode = parent.AddDeviceValue<string>("CustomerCode");

            EndOfMetrologicalDay = parent.AddDeviceValue<TimeSpan?>("EndOfMetrologicalDay");

            FirmwareUploadStatus = parent.AddDeviceValue<FirmwareUploadStatus>("FirmwareUploadStatus");
            FirmwareToBeUploaded = parent.AddDeviceValue<EnigmaFirmwareToBeUploaded>("FirmwareToBeUploadedVersion");

            RawReadStatisticChannelsLog1 = parent.AddDeviceValue<object>("RawReadStatisticChannelsLog1");
            RawReadStatisticChannelsLog2 = parent.AddDeviceValue<object>("RawReadStatisticChannelsLog2");
            RawReadStatisticChannelsLog3 = parent.AddDeviceValue<object>("RawReadStatisticChannelsLog3");

            RawReadContinuousChannelsLog1 = parent.AddDeviceValue<object>("RawReadContinuousChannelsLog1");
            RawReadContinuousChannelsLog2 = parent.AddDeviceValue<object>("RawReadContinuousChannelsLog2");
            RawReadContinuousChannelsLog3 = parent.AddDeviceValue<object>("RawReadContinuousChannelsLog3");
        }

        public IDeviceValue<object> RawReadAnagraficaDispositivo { get; protected set; }
        public IDeviceValue<object> RawReadModemConfiguration { get; protected set; }

        public IDeviceValue<EnigmaDisco> Disco { get; protected set; }

        public IDeviceValue<EnigmaGprsCommunication> PrimaryGprsAddress { get; protected set; }

        public IDeviceValue<string> PrimaryDataClientNumber { get; protected set; }

        public IDeviceValue<string> SMSMainClientNumber { get; protected set; }

        public IDeviceValue<string> SMSPostcardsClientNumber { get; protected set; }

        public IDeviceValue<string> SMSAlarmsClientNumber { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel1 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel2 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel3 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel4 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel5 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel6 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel7 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel8 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel9 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel10 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel11 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel12 { get; protected set; }

        public IDeviceValue<EnigmaNetworkCouplingStrategy> GSMNetworkCouplingStrategy { get; protected set; }

        public IDeviceValue<bool> IsResetModemPowerOnCurrentCount { get; protected set; }

        public IDeviceValue<string> TelephoneOperatorsRoamingCodes { get; protected set; }

        public IDeviceValue<EnigmaDeviceWorkingModeValues> DeviceWorkingModeValue { get; protected set; }
        public IDeviceValue<EnigmaPowerSupplyModeValues> PowerSupplyModeValue { get; protected set; }

        public IDeviceValue<EnigmaRefreshIntervals> RefreshInterval { get; protected set; }

        public IDeviceValue<EnigmaChannelConfiguration> Channel1Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel1Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel2Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel2Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel3Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel3Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel4Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel4Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel5Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel5Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel6Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel6Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel7Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel7Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel8Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel8Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel9Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel9Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel10Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel10Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel11Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel11Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel12Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel12Configuration { get; protected set; }

        public IDeviceValue<EnigmaPostCardReasonValues> PostCardReasonValue { get; protected set; }

        public IDeviceValue<int?> BatteryPercent { get; protected set; }

        public IDeviceValue<EnigmaModemStatus> ModemStatus { get; protected set; }
        public IDeviceValue<EnigmaModemConfigurationStatus> ModemConfigurationStatus { get; protected set; }

        public IDeviceValue<string> AuthorityCode { get; protected set; }

        public IDeviceValue<GeoPosition> GeoPosition { get; protected set; }

        public IDeviceValue<string> CustomerCode { get; protected set; }

        public IDeviceValue<TimeSpan?> EndOfMetrologicalDay { get; protected set; }

        public IDeviceValue<FirmwareUploadStatus> FirmwareUploadStatus { get; protected set; }
        public IDeviceValue<EnigmaFirmwareToBeUploaded> FirmwareToBeUploaded { get; protected set; }

        public IDeviceValue<object> RawReadStatisticChannelsLog1 { get; protected set; }
        public IDeviceValue<object> RawReadStatisticChannelsLog2 { get; protected set; }
        public IDeviceValue<object> RawReadStatisticChannelsLog3 { get; protected set; }

        public IDeviceValue<object> RawReadContinuousChannelsLog1 { get; protected set; }
        public IDeviceValue<object> RawReadContinuousChannelsLog2 { get; protected set; }
        public IDeviceValue<object> RawReadContinuousChannelsLog3 { get; protected set; }
    }
}
