using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public enum DLMSAutoConnectMode : byte
    {
        NoAutoDialling = 0,
        AllowedAnytime = 1,
        AllowedCallingWindow = 2,
        RegularAutoDiallingAllowedCallingWindow = 3,
        SmsSendingPlmn = 4,
        SmsSendingPstn = 5,
        EmailSending = 6,
        PermanentlyConnected = 101,
        PermanentlyConnectedAllowedCallingWindow = 102,
        PermanentlyConnectedAllowedCallingWindowOrConnectMethod = 103,
        ConnectMethod = 104,
    }

    public static class DLMSAutoConnectModeExtensions
    {
        public static bool IsCommunicationEnabled(this DLMSAutoConnectMode mode, DeviceModelNames modelName)
        {
            bool enabled;

            switch (modelName)
            {
                case DeviceModelNames.SAMGAS_RSE_GSM:
                case DeviceModelNames.SAMGAS_RSE_NBIOT:
                case DeviceModelNames.DIGICOM_GATEWAY:
                case DeviceModelNames.TIESSE_GATEWAY:
                case DeviceModelNames.MENOWATT_GATEWAY:
                case DeviceModelNames.TEXNOPARK_RSE_GSM:
                case DeviceModelNames.FIORENTINI_HME_GSM:
                    enabled = mode == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod || mode == DLMSAutoConnectMode.ConnectMethod;
                    break;

                default:
                    enabled = mode == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod;
                    break;
            }

            return enabled;
        }
    }
}
