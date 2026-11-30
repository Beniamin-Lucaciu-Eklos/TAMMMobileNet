using RETIAMM.Contracts.Devices;

namespace RETIAMM.Resources.Comm
{
    public static class ResourcesHelper
    {
        public static string GetValveOutputStateDescription(bool state)
        {
            return state ? Resources.ValveOutputStateOpened : Resources.ValveOutputStateClosed;
        }

        public static string GetPM1RFModeDescription(bool rfMode)
        {
            return rfMode ? Resources.PM1RFModeActive : Resources.PM1RFModeInactive;
        }

        public static string GetPM1IsOrfanoDescription(bool isOrfano)
        {
            return isOrfano ? Resources.PM1IsOrfano : Resources.PM1IsNotOrfano;
        }

        public static string GetNetworkStatusConnectionStateDescription(bool isNetworkStatusConnectionStateOk)
        {
            return isNetworkStatusConnectionStateOk ? Resources.NetworkStatusConnectionStateKo : Resources.NetworkStatusConnectionStateOk;
        }

        public static string GetNetworkStatusCommunicationSessionDescription(bool isCommunicationTimeout)
        {
            return isCommunicationTimeout ? Resources.NetworkStatusCommunicationSessionTimeout : Resources.NetworkStatusCommunicationSessionValid;
        }

        public static string GetNetworkStrategyDescription(UniTSPP4NetworkStrategy strategy)
        {
            string currentStrategy = null;

            switch (strategy)
            {
                case UniTSPP4NetworkStrategy.Disconnected:
                    currentStrategy = Resources.NetworkStrategyDisconnected;
                    break;
                case UniTSPP4NetworkStrategy.Normal:
                    currentStrategy = Resources.NetworkStrategyNormal;
                    break;
                case UniTSPP4NetworkStrategy.Orphan:
                    currentStrategy = Resources.NetworkStrategyOrphan;
                    break;
            }
            
            return currentStrategy;
        }

        public static string GetLocalizedDBDescription<T>(T enumEntry)
        {
            return RETIAMM.Resources.ResourcesHelper.GetLocalizedDBDescription(Resources.ResourceManager, enumEntry);
        }

        public static string GetModemStatusDescription(ModemStatus status)
        {
            switch (status)
            {
                case ModemStatus.On:
                    return Resources.ModemStatusOn;

                case ModemStatus.Off:
                default:
                    return Resources.ModemStatusOff;
            }
        }
    }
}
