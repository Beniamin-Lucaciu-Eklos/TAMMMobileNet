using RETIAMM.Comm.IEC21.Attributes.Metersit.Clock;
using RETIAMM.Comm.IEC21.Attributes.Metersit.Communication;
using RETIAMM.Comm.IEC21.Attributes.Metersit.Firmware;
using RETIAMM.Comm.IEC21.Attributes.Metersit.General;
using RETIAMM.Comm.IEC21.Attributes.Metersit.Valve;
using RETIAMM.Comm.IEC21.Methods;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21MetersitDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21MetersitDeviceOperationMap> _map = new Lazy<IEC21MetersitDeviceOperationMap>(() => new IEC21MetersitDeviceOperationMap());

        public static IEC21MetersitDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21MetersitDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationType.SRN_G, IEC21MetersitSRNAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PDR_G, IEC21MetersitPDRAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PDR_S, IEC21MetersitPDRAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.STA_G, IEC21MetersitDeviceStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CST_A, IEC21MetersitDeviceStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SNC_A, IEC21MetersitDeviceStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SCN_A, IEC21MetersitDeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FWV_G, IEC21MetersitFirmwareMetrologicalVersionAttribute.CreateInfo(),
            IEC21MetersitFirmwareNonMetrologicalVersionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, IEC21MetersitClockAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_S, IEC21MetersitClockAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DST_G, IEC21MetersitClockDaylightSavingsEnabledAttribute.CreateInfo(), IEC21MetersitClockDaylightSavingsBeginAttribute.CreateInfo(), IEC21MetersitClockDaylightSavingsEndAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DST_S, IEC21MetersitClockDaylightSavingsEnabledAttribute.CreateInfo(), IEC21MetersitClockDaylightSavingsBeginAttribute.CreateInfo(), IEC21MetersitClockDaylightSavingsEndAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVA_G, IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TVB_G, IEC21MetersitCurrentIndexOfConvertedVolumeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CVL_G, IEC21MetersitValveControlStateAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SVL_G, IEC21MetersitValveOutputStateAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CSV_A, IEC21MetersitValveOutputStateAttributeMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CHP_G, IEC21MetersitRFChannelAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CHP_S, IEC21MetersitRFChannelAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PS1_S, IEC21MetersitPM1PushSchedulerAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PS1_G, IEC21MetersitPM1PushSchedulerAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAL_G, IEC21MetersitWakeUpSchedulerAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_S, IEC21MetersitWakeUpSchedulerAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.MRF_A, IEC21MetersitRadioModuleCommutationDeviceFieldMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAS_S, IEC21MetersitAutoConnectModeMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.APN_G, IEC21MetersitActiveAPNAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_S, IEC21MetersitPassiveAPNAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SAC_G, IEC21MetersitActiveIpAttribute.CreateInfo(), IEC21MetersitActivePortAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SAC_S, IEC21MetersitPassiveIpAttribute.CreateInfo(), IEC21MetersitPassivePortAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PPP_G, IEC21MetersitActiveUsernameAttribute.CreateInfo(), IEC21MetersitActivePasswordAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PPP_S, IEC21MetersitPassiveUsernameAttribute.CreateInfo(), IEC21MetersitPassivePasswordAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PIN_G, IEC21MetersitActivePinAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_S, IEC21MetersitPassivePinAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.APG_A, IEC21MetersitPassiveGSMProfileActivationAttribute.CreateInfo(),
                                                            IEC21MetersitClockAttribute.CreateInfo());
        }
    }
}
