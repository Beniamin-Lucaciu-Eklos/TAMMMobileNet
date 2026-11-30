using RETIAMM.Common;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Globalization;
using System.Threading;
using TSM;

namespace RETIAMM.Comm.Dlms.Layers
{
    public class HDLCLayer : ConnectableLayerBase<HDLCSettings>
    {
        private const int DisconnectionTimeoutMSecs = 3000;

        public HDLC.Connection Connection { get; protected set; }

        public override bool IsConnected { get; protected set; }

        public HDLCSettings Settings { get; private set; }

        public override void Connect(HDLCSettings settings, ILowerLayer lowerLayer)
        {
            Settings = settings.ShallowCopy<HDLCSettings>();

            Disconnect(Settings);

            ConnectRetry(Settings.ConnectionRetries, () =>
            {
                int milliSecondsBetweenConnections = 0;

                uint localAddressLen = 1;
                uint localAddress = ComputeLocalAddress();
                uint remoteAddressLen = 1;
                uint RemoteAddress = 1;
                uint maxPDU = Settings.MaxPDU;

                switch (Settings.Identity.Model.ProtocolVersion)
                {
                    case ProtocolVersions.DLMS_LLSCP_JANZ:
                        milliSecondsBetweenConnections = 500;
                        break;

                    case ProtocolVersions.DLMS_UNITS_METERITALIA:
                        localAddressLen = 0;
                        remoteAddressLen = 0;
                        RemoteAddress = 0x00100001;
                        break;

                    case ProtocolVersions.DLMS_UNITS_MG_SICONIA:
                        localAddressLen = 1;
                        remoteAddressLen = 0;
                        RemoteAddress = 0x00100001;
                        maxPDU = 1024;
                        break;

                    default:
                        milliSecondsBetweenConnections = 0;
                        break;

                }
                Thread.Sleep(milliSecondsBetweenConnections);

                return HDLC.BeginConnect(lowerLayer, localAddressLen, localAddress, remoteAddressLen, RemoteAddress, maxPDU,
                                         Convert.ToUInt32(Settings.Timeout, CultureInfo.InvariantCulture),
                                         HDLCSettings.DefaultRetries, false, Settings.AvoidPacketSegmentation, null);
            },
            ar => Connection = HDLC.EndConnect(ar));

            IsConnected = true;
        }

        private uint ComputeLocalAddress()
        {
            switch (Settings.AssociationType)
            {
                case DeviceAssociationType.InstallerMaintainer:
                    return HDLCSettings.ClientIDInstallerMaintainer;

                case DeviceAssociationType.Management:
                    return HDLCSettings.ClientIDManagement;

                case DeviceAssociationType.FirmwareUpdate:
                    switch (Settings.Identity.Model.ProtocolVersion)
                    {
                        case ProtocolVersions.DLMS_LLSCP_JANZ:
                            return 3;

                        default:
                            return HDLCSettings.ClientIDManagement;
                    }

                case DeviceAssociationType.Public:
                    return HDLCSettings.ClientIDPublic;

                default:
                    throw new ArgumentException("DeviceAssociationType");
            }
        }

        public override void Disconnect(HDLCSettings settings)
        {
            try
            {
                Settings = settings != null ? settings.ShallowCopy<HDLCSettings>() : null;

                if (Connection != null)
                {
                    try
                    {
                        SafeDisconnect();
                    }
                    catch
                    {
                        //intentionally empty
                    }
                    finally
                    {
                        Connection = null;
                    }
                }
            }
            finally
            {
                IsConnected = false;
            }
        }

        private void SafeDisconnect()
        {
            ManualResetEvent mreDisconnectionEnded = new ManualResetEvent(false);

            Thread thDisconnect = this.CreateLocalizedBackgroundThread(() =>
            {
                try
                {
                    Connection.Disconnect();
                    Connection.Dispose();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
                finally
                {
                    mreDisconnectionEnded.Set();
                }
            }, ToString());

            thDisconnect.Start();
            if (!mreDisconnectionEnded.WaitOne(DisconnectionTimeoutMSecs))
                thDisconnect.Abort();
        }

        public override void Dispose()
        {
            Disconnect(null);
        }
    }
}