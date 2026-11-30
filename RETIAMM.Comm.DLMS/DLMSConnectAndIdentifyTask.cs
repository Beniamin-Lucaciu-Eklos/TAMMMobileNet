using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Methods;
using TSM;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common.Devices;

namespace RETIAMM.Comm.Dlms
{
    public class DLMSConnectAndIdentifyTask : ConnectAndIdentifyDeviceTask<DLMSSettings>
    {
        private HDLCLayer _hdlcLayer;
        private DLMSLayer _dlmsLayer;

        public DLMSConnectAndIdentifyTask(PhysicalLayer physicalLayer, HDLCLayer hdlcLayer, DLMSLayer dlmsLayer, DLMSSettings settings, IDevice device)
            : base(physicalLayer, settings, device)
        {
            _hdlcLayer = hdlcLayer;
            _dlmsLayer = dlmsLayer;
        }

        protected override void OnStartTask(IAsyncResult<ConnectionStatus> asyncResult)
        {
            try
            {
                Disconnect(Settings);

                PhysicalLayer.Connect(Settings, null);

                switch (Settings.AssociationType)
                {
                    case DeviceAssociationType.InstallerMaintainer:
                        if (!Settings.OmitQueryPublicInfo)
                            RetrievePublicInfo();
                        ReplyToServerChallengeByApplicationAssociation();
                        break;

                    case DeviceAssociationType.Management:
                        ConnectHDLCThenDLMS(Settings, PhysicalLayer);
                        if (!Settings.OmitQueryPublicInfo
                            && Settings.Identity.Model.ProtocolVersion != ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS
                            && Settings.Identity.Model.ProtocolVersion != ProtocolVersions.DLMS_LLSCP_JANZ)
                            RetrieveDeviceInfo(Settings, PhysicalLayer);

                        TULogger.WriteInfo("RetrieveDeviceInfo MG: FC: {0}", Settings.IdentityData.MgoFrameCounter.Value);

                        break;

                    case DeviceAssociationType.FirmwareUpdate:
                        ConnectHDLCThenDLMS(Settings, PhysicalLayer);
                        break;

                    case DeviceAssociationType.Public:
                        ConnectHDLCThenDLMS(Settings, PhysicalLayer);
                        if (!Settings.OmitQueryPublicInfo)
                            RetrieveDeviceInfo(Settings, PhysicalLayer);
                        break;

                    default:
                        throw new ArgumentException("DeviceAssociationType");
                }

                asyncResult.SetAsCompleted(ConnectionStatus.Connected, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Disconnect(null);
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void RetrievePublicInfo()
        {
            DLMSSettings settingsForPublic = Settings.ShallowCopy<DLMSSettings>();
            settingsForPublic.AssociationType = DeviceAssociationType.Public;
            try
            {
                ConnectHDLCThenDLMS(settingsForPublic, PhysicalLayer);

                List<DLMSFieldBase> attributesToRead = new List<DLMSFieldBase>();

                attributesToRead.Add(settingsForPublic.IdentityData.Ldn);

                if (settingsForPublic.IdentityData.IsIMFrameCounterSupported)
                    attributesToRead.Add(settingsForPublic.IdentityData.IMFrameCounter);

                if (settingsForPublic.IdentityData.IsMgoFrameCounterSupported)
                    attributesToRead.Add(settingsForPublic.IdentityData.MgoFrameCounter);

                if (settingsForPublic.IdentityData.IsMeteringPointIDSupported)
                    attributesToRead.Add(settingsForPublic.IdentityData.MeteringPointID);

                if (settingsForPublic.IdentityData.IsDeviceIDSupported)
                    attributesToRead.Add(settingsForPublic.IdentityData.DeviceID);

                using (DLMSReadTask tRead = new DLMSReadTask(_dlmsLayer.Connection, attributesToRead.ToArray()))
                {
                    ITaskResult<DLMSFieldBase[]> result = tRead.ExecuteSync();
                }

                if (settingsForPublic.IdentityData.Ldn.ValueException != null)
                    throw settingsForPublic.IdentityData.Ldn.ValueException;

                if (settingsForPublic.IdentityData.IsIMFrameCounterSupported
                    && settingsForPublic.IdentityData.IMFrameCounter.ValueException != null)
                    throw settingsForPublic.IdentityData.IMFrameCounter.ValueException;

                if (settingsForPublic.IdentityData.IsMgoFrameCounterSupported
                    && settingsForPublic.IdentityData.MgoFrameCounter.ValueException != null)
                    throw settingsForPublic.IdentityData.MgoFrameCounter.ValueException;

                if (settingsForPublic.IdentityData.IsMeteringPointIDSupported
                    && settingsForPublic.IdentityData.MeteringPointID.ValueException != null)
                    throw settingsForPublic.IdentityData.MeteringPointID.ValueException;

                if (settingsForPublic.IdentityData.IsDeviceIDSupported
                   && settingsForPublic.IdentityData.DeviceID.ValueException != null)
                    throw settingsForPublic.IdentityData.DeviceID.ValueException;
            }
            finally
            {
                _dlmsLayer.Disconnect(Settings);
                _hdlcLayer.Disconnect(Settings);
            }
        }

        private void RetrieveDeviceInfo(DLMSSettings dlmsSettings, PhysicalLayer physicalLayer)
        {
            List<DLMSFieldBase> attributesToRead = new List<DLMSFieldBase>();

            attributesToRead.Add(dlmsSettings.IdentityData.Ldn);

            bool neededIMFrameCounter = dlmsSettings.AssociationType != DeviceAssociationType.Management && dlmsSettings.IdentityData.IsIMFrameCounterSupported;
            bool neededMGFrameCounter = (dlmsSettings.AssociationType == DeviceAssociationType.Public || dlmsSettings.AssociationType == DeviceAssociationType.Management) && dlmsSettings.IdentityData.IsMgoFrameCounterSupported;

            if (neededIMFrameCounter)
                attributesToRead.Add(dlmsSettings.IdentityData.IMFrameCounter);

            if (neededMGFrameCounter)
                attributesToRead.Add(dlmsSettings.IdentityData.MgoFrameCounter);

            if (dlmsSettings.IdentityData.IsMeteringPointIDSupported)
                attributesToRead.Add(dlmsSettings.IdentityData.MeteringPointID);

            if (dlmsSettings.IdentityData.IsDeviceIDSupported)
                attributesToRead.Add(dlmsSettings.IdentityData.DeviceID);

            using (DLMSReadTask tRead = new DLMSReadTask(_dlmsLayer.Connection, attributesToRead.ToArray()))
            {
                ITaskResult<DLMSFieldBase[]> result = tRead.ExecuteSync();
            }

            if (dlmsSettings.IdentityData.Ldn.ValueException != null)
                throw dlmsSettings.IdentityData.Ldn.ValueException;

            if (neededIMFrameCounter
                && dlmsSettings.IdentityData.IMFrameCounter.ValueException != null)
                throw dlmsSettings.IdentityData.IMFrameCounter.ValueException;

            if (neededMGFrameCounter
                && dlmsSettings.IdentityData.MgoFrameCounter.ValueException != null)
                throw dlmsSettings.IdentityData.MgoFrameCounter.ValueException;

            if (dlmsSettings.IdentityData.IsMeteringPointIDSupported
                && dlmsSettings.IdentityData.MeteringPointID.ValueException != null)
                throw dlmsSettings.IdentityData.MeteringPointID.ValueException;

            if (dlmsSettings.IdentityData.IsDeviceIDSupported
               && dlmsSettings.IdentityData.DeviceID.ValueException != null)
                throw dlmsSettings.IdentityData.DeviceID.ValueException;
        }

        private void ReplyToServerChallengeByApplicationAssociation()
        {
            ConnectHDLCThenDLMS(Settings, PhysicalLayer);

            DLMS.SecurityContext.GCM gcm = _dlmsLayer.SecurityContext as DLMS.SecurityContext.GCM;
            if (gcm != null)
            {
                AAReplyToHLSAuthMethod authReply = new AAReplyToHLSAuthMethod(null);
                authReply.SetValue(gcm.GetAuthenticationTag(_dlmsLayer.Connection));

                using (DLMSWriteTask tAuthReply = new DLMSWriteTask(_dlmsLayer.Connection, authReply))
                {
                    ITaskResult<DLMSFieldBase[]> authReplyResult = tAuthReply.ExecuteSync();

                    if (authReply.ValueException != null)
                    {
                        throw authReply.ValueException;
                    }
                }
            }
        }

        private void ConnectHDLCThenDLMS(DLMSSettings settings, ILowerLayer lowerLayer)
        {
            try
            {
                _hdlcLayer.Connect(settings, lowerLayer);
            }
            catch (TSMStabilizedException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (TimeoutException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (Exception)
            {
                throw;
            }

            try
            {
                _dlmsLayer.Connect(settings, _hdlcLayer.Connection);
            }
            catch (TSMStabilizedException ex)
            {
                throw new DeviceAuthenticationFailException(ex);
            }
            catch (TimeoutException ex)
            {
                throw new DeviceAuthenticationFailException(ex);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void Disconnect(DLMSSettings settings)
        {
            if (settings != null)
            {
                if (!settings.KeepConnectionOpened)
                {
                    _dlmsLayer.Disconnect(settings);
                    _hdlcLayer.Disconnect(settings);
                }

                if (!settings.KeepPhysicalLayerOpened)
                    PhysicalLayer.Disconnect(settings);
            }
        }
    }
}
