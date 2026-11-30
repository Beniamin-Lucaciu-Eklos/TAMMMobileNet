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
    public class DLMSLayer : ConnectableLayerBase<DLMSSettings>
    {
        private const int DisconnectionTimeoutMSecs = 3000;

        public DLMS.SecurityContext SecurityContext { get; protected set; }

        public DLMS.Connection Connection { get; private set; }

        public override bool IsConnected { get; protected set; }

        public override void Connect(DLMSSettings settings, ILowerLayer lowerLayer)
        {
            Disconnect(settings);

            DLMS.SecurityContext securityContext = null;

            IDisposable connection = ConnectRetry(settings.ConnectionRetries, () => CreateDLMSConnection(settings, lowerLayer, out securityContext));

            SecurityContext = securityContext;
            Connection = (DLMS.Connection)connection;
            IsConnected = true;
        }

        private DLMS.Connection CreateDLMSConnection(DLMSSettings settings, ILowerLayer lowerLayer, out DLMS.SecurityContext securityContext)
        {
            DLMS.Connection cnnDLMS = null;
            try
            {
                switch (settings.AssociationType)
                {
                    case DeviceAssociationType.Public:
                        cnnDLMS = CreateDLMSConnectionForPublic(settings, lowerLayer, out securityContext);
                        break;

                    case DeviceAssociationType.InstallerMaintainer:
                        cnnDLMS = CreateDLMSConnectionForInstallerMaintainer(settings, lowerLayer, out securityContext);
                        break;

                    case DeviceAssociationType.Management:
                        cnnDLMS = CreateDLMSConnectionForManagement(settings, lowerLayer, out securityContext);
                        break;

                    case DeviceAssociationType.FirmwareUpdate:
                        cnnDLMS = CreateDLMSConnectionForFirmwareUpdate(settings, lowerLayer, out securityContext);
                        break;

                    default:
                        throw new ArgumentException("DeviceAssociationType");
                }

                IsConnected = true;
            }
            catch
            {
                IsConnected = false;
                throw;
            }

            return cnnDLMS;
        }

        private DLMS.Connection CreateDLMSConnectionForPublic(DLMSSettings settings, ILowerLayer lowerLayer, out DLMS.SecurityContext securityContext)
        {
            DLMS.Conformance conformance;
            DLMS.Connection cnnDLMS;

            switch (settings.Identity.Model.ProtocolVersion)
            {
                case ProtocolVersions.DLMS_UNITS_TIESSE:
                    conformance = DLMS.Conformance.Get | DLMS.Conformance.BlockTransferOnGet
                                    | DLMS.Conformance.MultipleReferences | DLMS.Conformance.Select;
                    securityContext = null;
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                            settings.MaxPDU - 32, conformance, DLMSSettings.LocalSystemTitleForPublic);
                    break;

                case ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS:
                    conformance = DLMS.Conformance.UNITSMinimumRequirements;
                    securityContext = new DLMS.SecurityContext.NoCryptNoAuth();
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                            settings.MaxPDU - 32, conformance, securityContext,
                                            DLMSSettings.LocalSystemTitleForInstallerMaintainer,
                                            DLMSSettings.LocalSystemTitleForInstallerMaintainer);
                    break;

                case ProtocolVersions.DLMS_UNITS_METERITALIA:
                    conformance = DLMS.Conformance.Get;
                    securityContext = new DLMS.SecurityContext.NoCryptNoAuth();
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                            settings.MaxPDU - 32, conformance, securityContext,
                                            DLMSSettings.LocalSystemTitleForPublicMeterItaliaEFEG4,
                                            DLMSSettings.LocalSystemTitleForPublicMeterItaliaEFEG4);
                    break;

                case ProtocolVersions.DLMS_UNITS_MG_SICONIA:
                    conformance = DLMS.Conformance.Get;
                    securityContext = new DLMS.SecurityContext.NoCryptNoAuth();
                    uint maxPDU = 1024;
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                        maxPDU - 32, conformance, DLMSSettings.LocalSystemTitleForPublic);
                    break;

                default:
                    conformance = DLMS.Conformance.Get;
                    securityContext = null;
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                            settings.MaxPDU - 32, conformance, DLMSSettings.LocalSystemTitleForPublic);
                    break;
            }

            return cnnDLMS;
        }

        private DLMS.Connection CreateDLMSConnectionForInstallerMaintainer(DLMSSettings settings, ILowerLayer lowerLayer, out DLMS.SecurityContext securityContext)
        {
            DLMS.Conformance conformance;
            DLMS.Connection cnnDLMS;
            uint imFrameCounter;

            if (settings.IdentityData.IsIMFrameCounterSupported)
            {
                settings.IdentityData.IMFrameCounter.SetValue(settings.IdentityData.IMFrameCounter.Value + 1 + settings.Identity.Model.FrameCounterShift);
                imFrameCounter = settings.IdentityData.IMFrameCounter.Value;
            }
            else
                imFrameCounter = 1;

            switch (settings.Identity.Model.ProtocolVersion)
            {
                case ProtocolVersions.DLMS_UNITS_METERITALIA:
                    conformance = DLMS.Conformance.GenericProtection | DLMS.Conformance.Get | DLMS.Conformance.Set | DLMS.Conformance.Exec;
                    securityContext = new DLMS.SecurityContext.GCM(settings.Key, imFrameCounter, ComputeUserID(settings),
                                                                    DLMS.SecurityContext.GCM.SpecialHandling.MeterItaliaEFG4);

                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout), settings.MaxPDU - 32,
                                            conformance, securityContext, DLMSSettings.LocalSystemTitleForInstallerMaintainer,
                                            settings.IdentityData.Ldn.SystemTitle);
                    break;

                default:
                    conformance = DLMS.Conformance.UNITSMinimumRequirements | DLMS.Conformance.Exec;

                    if (!settings.Key.IsNullOrWhiteSpace())
                        securityContext = new DLMS.SecurityContext.GCM(settings.Key, imFrameCounter, ComputeUserID(settings),
                                                                        DLMS.SecurityContext.GCM.SpecialHandling.None);
                    else
                        securityContext = null;

                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout), settings.MaxPDU - 32,
                                            conformance, securityContext, DLMSSettings.LocalSystemTitleForInstallerMaintainer,
                                            settings.IdentityData.Ldn.SystemTitle);
                    break;
            }

            return cnnDLMS;
        }

        private DLMS.Connection CreateDLMSConnectionForManagement(DLMSSettings settings, ILowerLayer lowerLayer, out DLMS.SecurityContext securityContext)
        {
            DLMS.Conformance conformance;
            DLMS.Connection cnnDLMS;
            uint mgoFrameCounter;

            if (settings.IdentityData.IsMgoFrameCounterSupported)
            {
                settings.IdentityData.MgoFrameCounter.SetValue(settings.IdentityData.MgoFrameCounter.Value + 1 + settings.Identity.Model.FrameCounterShift);
                mgoFrameCounter = settings.IdentityData.MgoFrameCounter.Value;

                TULogger.WriteInfo("Connect for MG: incrementing FC, new value:{0}", mgoFrameCounter.ToString());
            }
            else
                mgoFrameCounter = 1;

            switch (settings.Identity.Model.ProtocolVersion)
            {
                case ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS:
                    conformance = DLMS.Conformance.UNITSMinimumRequirements;
                    securityContext = new DLMS.SecurityContext.LLSClearPassword(settings.Key);
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                            settings.MaxPDU - 32, conformance, securityContext,
                                            DLMSSettings.LocalSystemTitleForManagement, DLMSSettings.LocalSystemTitleForManagement);
                    break;

                case ProtocolVersions.DLMS_LLSCP_JANZ:
                    conformance = DLMS.Conformance.Get | DLMS.Conformance.BlockTransferOnGet | DLMS.Conformance.Set | DLMS.Conformance.Exec;
                    securityContext = new DLMS.SecurityContext.LLSClearPassword(settings.Identity.Keys.KEYC.HexStringToByteArray());
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                            settings.MaxPDU - 32, conformance, securityContext,
                                            DLMSSettings.LocalSystemTitleForManagement, new byte[8]);
                    break;

                case ProtocolVersions.DLMS_UNITS_MG_SICONIA:
                    securityContext = new DLMS.SecurityContext.GCM(settings.Key,
                                                                   mgoFrameCounter,
                                                                   ComputeUserID(settings),
                                                                   DLMS.SecurityContext.GCM.SpecialHandling.None);
                    cnnDLMS = DLMS.CreatePreEstablished(lowerLayer,
                                                        Convert.ToUInt32(20000, CultureInfo.InvariantCulture),
                                                        settings.MaxPDU - 32,
                                                        securityContext,
                                                        DLMSSettings.LocalSystemTitleForManagement,
                                                        settings.IdentityData.Ldn.SystemTitle);

                    break;

                default:
                    conformance = DLMS.Conformance.UNITSMinimumRequirements;

                    if (!settings.Key.IsNullOrWhiteSpace())
                        securityContext = new DLMS.SecurityContext.GCM(settings.Key, mgoFrameCounter, ComputeUserID(settings),
                                                                         DLMS.SecurityContext.GCM.SpecialHandling.None);
                    else
                        securityContext = null;

                    cnnDLMS = DLMS.CreatePreEstablished(lowerLayer,
                                                        Convert.ToUInt32(settings.Timeout, CultureInfo.InvariantCulture),
                                                        settings.MaxPDU - 32, securityContext,
                                                        DLMSSettings.LocalSystemTitleForManagement, settings.IdentityData.Ldn.SystemTitle);
                    break;
            }

            return cnnDLMS;
        }


        private DLMS.Connection CreateDLMSConnectionForFirmwareUpdate(DLMSSettings settings, ILowerLayer lowerLayer, out DLMS.SecurityContext securityContext)
        {
            DLMS.Conformance conformance;
            DLMS.Connection cnnDLMS;
            uint mgoFrameCounter;

            if (settings.IdentityData.IsMgoFrameCounterSupported)
            {
                settings.IdentityData.MgoFrameCounter.SetValue(settings.IdentityData.MgoFrameCounter.Value + 1 + settings.Identity.Model.FrameCounterShift);
                mgoFrameCounter = settings.IdentityData.MgoFrameCounter.Value;
            }
            else
                mgoFrameCounter = 1;

            switch (settings.Identity.Model.ProtocolVersion)
            {
                case ProtocolVersions.DLMS_LLSCP_JANZ:
                    conformance = DLMS.Conformance.Get | DLMS.Conformance.Set | DLMS.Conformance.Exec;
                    securityContext = new DLMS.SecurityContext.LLSClearPassword(settings.Identity.Keys.KEYC.HexStringToByteArray());
                    cnnDLMS = DLMS.Connect(lowerLayer, ComputeTimeoutBasedOnHdlcRetries(settings.Timeout),
                                            settings.MaxPDU - 32, conformance, securityContext,
                                            DLMSSettings.LocalSystemTitleForManagement, DLMSSettings.LocalSystemTitleForManagement);
                    break;

                default:
                    throw new NotImplementedException("Not implemented ProtocolVersions on DLMS Connection for FirmwareUpdate association");

            }

            return cnnDLMS;
        }

        private uint ComputeTimeoutBasedOnHdlcRetries(int timeoutMsecs)
        {
            uint finalTimeoutMsecs = Convert.ToUInt32(timeoutMsecs * (HDLCSettings.DefaultRetries + 1), CultureInfo.InvariantCulture);
            return finalTimeoutMsecs;
        }

        private byte ComputeUserID(DLMSSettings settings)
        {
            switch (settings.Identity.Model.ProtocolVersion)
            {
                case ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS:
                    return 0;

                default:
                    switch (settings.Identity.Model.With(x => x.Name))
                    {
                        case DeviceModelNames.SAMGAS_RSE_GSM:
                        case DeviceModelNames.SAMGAS_RSE_169:
                        case DeviceModelNames.SAMGAS_RSE_NBIOT:
                        case DeviceModelNames.DIGICOM_GATEWAY:
                        case DeviceModelNames.TEXNOPARK_RSE_GSM:
                        case DeviceModelNames.FIORENTINI_HME_GSM:
                            return (byte)(DLMSSettings.DefaultUserID | 0x80);

                        default:
                            return DLMSSettings.DefaultUserID;
                    }
            }
        }

        public override void Disconnect(DLMSSettings settings)
        {
            try
            {
                if (Connection != null)
                {
                    try
                    {
                        if (settings != null && SecurityContext != null)
                        {
                            if (settings.AssociationType == DeviceAssociationType.InstallerMaintainer)
                            {
                                if (settings.IdentityData.IsIMFrameCounterSupported)
                                {
                                    DLMS.SecurityContext.GCM gcm = SecurityContext as DLMS.SecurityContext.GCM;
                                    if (gcm != null)
                                    {
                                        uint nextIMFrameCounter = gcm.GetLocalFrameCounter(Connection) + 1;
                                        settings.IdentityData.IMFrameCounter.SetValue(nextIMFrameCounter);
                                    }
                                }
                            }
                            else if (settings.AssociationType == DeviceAssociationType.Management)
                            {
                                if (settings.IdentityData.IsMgoFrameCounterSupported)
                                {
                                    DLMS.SecurityContext.GCM gcm = SecurityContext as DLMS.SecurityContext.GCM;
                                    if (gcm != null)
                                    {
                                        uint nextMGFrameCounter = gcm.GetLocalFrameCounter(Connection) + 1;
                                        settings.IdentityData.MgoFrameCounter.SetValue(nextMGFrameCounter);

#if DEBUG
                                        TULogger.WriteInfo("Disconnect for MG: incrementing FC, new value:{0}", nextMGFrameCounter.ToString());
#endif
                                    }
                                }
                            }

                            if (IsConnected)
                            {
                                SafeDisconnect(settings);
                            }
                        }
                        else if (settings.Identity.Model.ProtocolVersion == ProtocolVersions.DLMS_LLSCP_JANZ)
                        {
                            if (IsConnected)
                            {
                                SafeDisconnect(settings);
                            }
                        }
                    }
                    catch
                    {
                        //intentionally empty
                    }
                    finally
                    {
                        SecurityContext = null;
                        Connection = null;
                    }
                }
            }
            finally
            {
                IsConnected = false;
            }
        }

        private void SafeDisconnect(DLMSSettings settings)
        {
            if (Connection == null)
                return;

            ManualResetEvent mreDisconnectionEnded = new ManualResetEvent(false);

            Thread thDisconnect = this.CreateLocalizedBackgroundThread(() =>
            {
                try
                {
                    if (settings.Identity.Model.SkipReleaseAssociation)
                        Connection.LowerLayer = null;

                    Connection.Disconnect();
                    Connection.Dispose();
                }
                catch (ThreadAbortException)
                {
                    TULogger.WriteError("DLMS connection: Unable to safely disconnect");
                    //intentionally empty
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
                finally
                {
                    Connection = null;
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