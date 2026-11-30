using RETIAMM.Comm.Enigma.Attributes.DroneKompact;
using RETIAMM.Comm.Enigma.Attributes.EnigmaBase;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Enigma
{
    public sealed class EnigmaDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<EnigmaDeviceOperationMap> _map = new Lazy<EnigmaDeviceOperationMap>(() => new EnigmaDeviceOperationMap());

        public static EnigmaDeviceOperationMap Instance { get { return _map.Value; } }

        private EnigmaDeviceOperationMap()
        {

            //APN, PPP , DES = K75
            //CAL,PIN = K77
            //DES = K76
            //STA,BTR= K61
            //DIS,SRN,AUC,GEO,CUS = K60
            //SMO,RTR = K62
            //SMS=K26
            //K63...K6E=C01..C12
            //CST,SCN,SMN,SNM=K21


            AddModelOpeParams(DeviceOperationType.K75_G, GprsCommunicationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K75_S, GprsCommunicationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K77_G, ModemConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K77_S, ModemConfigurationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K76_G, DataAndSmsPhoneNumbersAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K76_S, DataAndSmsPhoneNumbersAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K61_G, DeviceDiagnosticsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K60_G, AnagraficaDispositivoAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K60_S, AnagraficaDispositivoAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K62_G, DeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K26_A, PostCardSMSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K63_G, Channel1ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K64_G, Channel2ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K65_G, Channel3ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K66_G, Channel4ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K67_G, Channel5ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K68_G, Channel6ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K69_G, Channel7ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6A_G, Channel8ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6B_G, Channel9ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6C_G, Channel10ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6D_G, Channel11ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6E_G, Channel12ConfigurationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K63_S, Channel1ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K64_S, Channel2ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K65_S, Channel3ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K66_S, Channel4ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K67_S, Channel5ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K68_S, Channel6ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K69_S, Channel7ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6A_S, Channel8ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6B_S, Channel9ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6C_S, Channel10ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6D_S, Channel11ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.K6E_S, Channel12ConfigurationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.K21_A, DeviceStatusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FWS_A, UploadFirmwareStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FWR_A, UploadFirmwareResetAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FIT_A, UploadFirmwareStartAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FBT_T, UploadFirmwareLoadPageAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FAI_A, UploadFirmwareForceLoadAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FWP_A, RestorePreviousFirmwareVersionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LGI_G, StatisticChannelsLog1Attribute.CreateInfo(),
                                                            StatisticChannelsLog2Attribute.CreateInfo(),
                                                            StatisticChannelsLog3Attribute.CreateInfo(),
                                                            ContinuousChannelsLog1Attribute.CreateInfo(),
                                                            ContinuousChannelsLog2Attribute.CreateInfo(),
                                                            ContinuousChannelsLog3Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LGI_S, StatisticChannelsLog1Attribute.CreateInfo(),
                                                            StatisticChannelsLog2Attribute.CreateInfo(),
                                                            StatisticChannelsLog3Attribute.CreateInfo(),
                                                            ContinuousChannelsLog1Attribute.CreateInfo(),
                                                            ContinuousChannelsLog2Attribute.CreateInfo(),
                                                            ContinuousChannelsLog3Attribute.CreateInfo());
        }
    }
}
