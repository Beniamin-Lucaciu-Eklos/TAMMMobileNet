using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Common;
using RETIAMM.Comm.Helpers;
using RETIAMM.Contracts.Devices;
using System.Management;
using RETIAMM.Contracts.Services;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Common.Security;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Common.Services;
using RETIAMM.BL.Devices.Models.Helpers;
using RETIAMM.BL.Settings;
using System.Net;

namespace RETIAMM.BL.Services
{
    public class AMMServiceProxy : WCFClientProxy<MDMServiceAMMClient, IMDMServiceAMM>, IAMMServiceProxy
    {
        private const string DefaultIPAddress = "127.0.0.1";
        private const string TAMMMobileApiKey = "TAMMMOBILEAPIKEY999!";
        private IMediator _mediator;

        public AMMServiceProxy(IUserContext userContext, string remoteAddress, IMediator mediator)
            : base(remoteAddress)
        {
            UserContext = userContext;
            _mediator = mediator;
            RetryLoginAfterFail = true;
        }

        protected override MDMServiceAMMClient OnCreateClient()
        {
            BasicHttpBinding binding = new BasicHttpBinding();
            binding.MaxReceivedMessageSize = 2147483647;

            if ((new Uri(RemoteAddress).Scheme == Uri.UriSchemeHttps))
            {
                binding.Security.Mode = BasicHttpSecurityMode.Transport;
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
                ServicePointManager.ServerCertificateValidationCallback = ((sender, certificate, chain, sslPolicyErrors) => true);
                SecurityProtocolType UnsupportedSecurityProtocolTypeTls2In40 = (SecurityProtocolType)3072;
                //SecurityProtocolType UnsupportedSecurityProtocolTypeTls3In40 = (SecurityProtocolType)12288;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3
                                                        | SecurityProtocolType.Tls
                                                        | UnsupportedSecurityProtocolTypeTls2In40
                                                        /*| UnsupportedSecurityProtocolTypeTls3In40*/;
            }

            MDMServiceAMMClient client = new MDMServiceAMMClient(binding, new EndpointAddress(RemoteAddress));
            return client;
        }

        public bool RetryLoginAfterFail { get; set; }

        public bool IsSacModuleEnabled { get { return CFGNEGDB.IsSacModuleEnabled(UserContext.IDN); } }

        public WebServiceOutcome<AZI_AMM[]> GetAZIItems()
        {
            try
            {
                AZI_AMM[] aziItems;
                DataOutcomes outcome = Client.GetAZIItems(out aziItems, TAMMMobileApiKey);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<AZI_AMM[]>(outcome, aziItems);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<AZI_AMM[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<OPE_AMM[]> GetOPEItems()
        {
            try
            {
                OPE_AMM[] opeItems;
                DataOutcomes outcome = Client.GetOPEItems(out opeItems, TAMMMobileApiKey);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<OPE_AMM[]>(outcome, opeItems);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<OPE_AMM[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<FLATCFGNEG[]> GetFlatConfigurationItems()
        {
            try
            {
                FLATCFGNEG[] configurationItems;
                DataOutcomes outcome = Client.GetFlatCFGItems(out configurationItems, TAMMMobileApiKey);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<FLATCFGNEG[]>(outcome, configurationItems);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<FLATCFGNEG[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<bool?> CheckTSMLibraryActivation()
        {
            try
            {
                LibraryMode mode = GetTSMLibraryMode();
                byte[] nodeID = TSMActivationHelper.GetNodeID();
                byte[] activationKey = TSMActivationHelper.GetActivationKey();
                bool? isActivationValid;
                DataOutcomes outcome = Client.CheckTSMLibrary(out isActivationValid, TAMMMobileApiKey, mode, nodeID, activationKey);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<bool?>(outcome, isActivationValid);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<bool?>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<byte[]> GetTSMLibraryActivationKey()
        {
            try
            {
                LibraryMode mode = GetTSMLibraryMode();
                byte[] nodeID = TSMActivationHelper.GetNodeID();
                string nodeInfo = GetTSMLibraryNodeInfo();
                string descrEsito = null;
                byte[] activationKey;
                DataOutcomes outcome = Client.ActivateTSMLibrary(out activationKey, TAMMMobileApiKey, mode, nodeID, nodeInfo, descrEsito);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<byte[]>(outcome, activationKey);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<byte[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome RevokeTSMLibrary()
        {
            try
            {
                LibraryMode mode = GetTSMLibraryMode();
                byte[] nodeID = TSMActivationHelper.GetNodeID();
                string nodeInfo = GetTSMLibraryNodeInfo();
                byte[] activationKey = TSMActivationHelper.GetActivationKey();
                string descrEsito = null;
                DataOutcomes outcome = Client.RevokeTSMLibrary(TAMMMobileApiKey, mode, nodeID, activationKey, descrEsito);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome(outcome);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome(DataOutcomes.OtherErrors, ex);
            }
        }

        private LibraryMode GetTSMLibraryMode()
        {
            return LibraryMode.HandHeldTerminal;
        }

        private string GetTSMLibraryNodeInfo()
        {
            string identifyingNumber = null;
            string name = null;
            string vendor = null;
            string version = null;

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_ComputerSystemProduct");
            foreach (var obj in searcher.Get())
            {
                identifyingNumber = obj["IdentifyingNumber"] as string;
                name = obj["Name"] as string;
                vendor = obj["Vendor"] as string;
                version = obj["Version"] as string;
                break;
            }

            string nodeInfo = string.Format("{0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}", Environment.MachineName, Environment.OSVersion, Environment.UserDomainName, Environment.UserName,
                                            identifyingNumber, name, vendor, version);
            return nodeInfo;
        }

        public WebServiceOutcome<ILoginInfoExtended> LoginByUsernameAndPassword(string idn, string username, string password)
        {
            try
            {
                string tokenDate;
                DataOutcomes outcome = Client.GetTokenDate(out tokenDate);

                ILoginInfoExtended loginInfoExtended = new LoginInfoExtendedEx(idn, username, password, LoginMode.ByPassword, tokenDate, DefaultIPAddress);

                if (outcome == DataOutcomes.Success)
                {
                    UpdateWebServiceStatus(WebServiceStatus.Online);
                    WebServiceOutcome<UserAuthenticationResult> loginOutcome = LoginCore(loginInfoExtended.LoginInfo);
                    UserAuthenticationResult uar = loginOutcome.Result;
                    loginInfoExtended.SetAuthenticationResult(uar.Token, uar.Operator, uar.Outcome, true);
                    return new WebServiceOutcome<ILoginInfoExtended>(loginOutcome.Outcome, loginInfoExtended);
                }
                else
                {
                    UpdateWebServiceStatus(WebServiceStatus.Offline);
                    loginInfoExtended.SetAuthenticationResult(null, null, LoginOutcomesExtended.WrongLoginInfo, false);
                    return new WebServiceOutcome<ILoginInfoExtended>(outcome, loginInfoExtended);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<ILoginInfoExtended>(DataOutcomes.OtherErrors, ex, new LoginInfoExtendedEx(idn, username, password, LoginMode.ByPassword, null, DefaultIPAddress));
            }
        }

        public WebServiceOutcome<ILoginInfoExtended> LoginByIdnAndBarcode(string idn, string barcode)
        {
            try
            {
                string tokenDate;
                DataOutcomes outcome = Client.GetTokenDate(out tokenDate);

                ILoginInfoExtended loginInfoExtended = new LoginInfoExtendedEx(idn, null, barcode, LoginMode.ByBarcode, tokenDate, DefaultIPAddress);

                if (outcome == DataOutcomes.Success)
                {
                    UpdateWebServiceStatus(WebServiceStatus.Online);
                    WebServiceOutcome<UserAuthenticationResult> loginOutcome = LoginCore(loginInfoExtended.LoginInfo);
                    UserAuthenticationResult uar = loginOutcome.Result;
                    loginInfoExtended.SetAuthenticationResult(uar.Token, uar.Operator, uar.Outcome, true);
                    return new WebServiceOutcome<ILoginInfoExtended>(loginOutcome.Outcome, loginInfoExtended);
                }
                else
                {
                    UpdateWebServiceStatus(WebServiceStatus.Offline);
                    loginInfoExtended.SetAuthenticationResult(null, null, LoginOutcomes.WrongLoginInfo, false);
                    return new WebServiceOutcome<ILoginInfoExtended>(outcome, loginInfoExtended);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<ILoginInfoExtended>(DataOutcomes.OtherErrors, ex, new LoginInfoExtendedEx(idn, null, barcode, LoginMode.ByBarcode, null, DefaultIPAddress));
            }
        }

        private WebServiceOutcome<UserAuthenticationResult> LoginCore(LoginInfo loginInfo)
        {
            try
            {
                UserAuthenticationResult authResult;
                LoginOutcomes outcome = Client.Login(out authResult, loginInfo);
                if (authResult == null)
                    authResult = new UserAuthenticationResult() { Outcome = outcome };

                DataOutcomes dataOutcome = outcome == LoginOutcomes.Success
                                            || outcome == LoginOutcomes.SuccessAndMustChangePassword
                                            ? DataOutcomes.Success : DataOutcomes.OtherErrors;
                return new WebServiceOutcome<UserAuthenticationResult>(dataOutcome, authResult);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return new WebServiceOutcome<UserAuthenticationResult>(DataOutcomes.OtherErrors, ex, new UserAuthenticationResult() { Outcome = LoginOutcomes.OtherErrors });
            }
        }

        private bool RetrySilentLoginButDontLogoutIfFail()
        {
            try
            {
                if (!RetryLoginAfterFail || UserContext.IsEmpty)
                    return false;

                WebServiceOutcome<ILoginInfoExtended> loginOutcome = LoginByUsernameAndPassword(UserContext.IDN, UserContext.USN, UserContext.CleanValue);
                if (loginOutcome.Result.Outcome == LoginOutcomesExtended.Success)
                    UserContext.Attach(loginOutcome.Result);

                UpdateWebServiceStatus(WebServiceStatus.Online);
                return loginOutcome.Result.Outcome == LoginOutcomesExtended.Success;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return false;
            }
        }

        public WebServiceOutcome<MDMSecurityKeys> GetSecurityKeys(IDeviceIdentity identity)
        {
            try
            {
                MDMSecurityKeys securityKeys = new MDMSecurityKeys();
                MDMKey[] result = null;
                bool isCtr = identity.Model.Protocol == PROTValues.CTR;
                string profile = isCtr ? identity.Keys.USN0 : null;
                string modelName = identity.Model.Name.GetWSValue();
                string idtlt = isCtr ? identity.MeteringPointID.Value : FormatSerialNumberForRequests(identity);

                DataOutcomes outcome = SecureCall(() => Client.GetSecurityKeysNew(out result,
                                        UserContext.Token, identity.Idn, idtlt, modelName, profile), DataOutcomes.NoLogged);
                securityKeys.WSProfile = profile;
                securityKeys.WSModelName = modelName;
                securityKeys.WSIDTLT = idtlt;

                if (result != null && result.Length > 0)
                {
                    securityKeys.WSKeys = result;
                    securityKeys.Keys = DeviceKeys.Create(securityKeys.WSKeys[0], identity.Model.ProtocolVersion);
                }

                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<MDMSecurityKeys>(outcome, securityKeys);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<MDMSecurityKeys>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome SetOfflineManagementFrameCounter(IDeviceIdentity identity)
        {
            try
            {
                string formattedSerialNumber = FormatSerialNumberForRequests(identity);
                uint lastReceivedFrameCounter = identity.MGFrameCounter.Value;
                DataOutcomes outcome = SecureCall(() => Client.SetOfflineManagementFrameCounter(UserContext.Token, formattedSerialNumber, lastReceivedFrameCounter), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome(outcome);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<PreProtectedManagementCommandFrame[]> BuildPreProtectedManagementCommand(IDeviceIdentity identity, string fileName)
        {
            try
            {
                PreProtected_EnableFWImageTransfer enableTransferMessageRequest = new PreProtected_EnableFWImageTransfer();
                enableTransferMessageRequest.ActivationDate = Constants.SamgasAllFwGenesisDateTime;
                enableTransferMessageRequest.FileName = fileName;
                enableTransferMessageRequest.IDTLT = FormatSerialNumberForRequests(identity);
                enableTransferMessageRequest.TipoComando = CommandSource.External;

                PreProtectedManagementCommandFrame[] result = null;
                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.BuildPreProtectedManagementCommand(out result, UserContext.Token, enableTransferMessageRequest), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<PreProtectedManagementCommandFrame[]>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<PreProtectedManagementCommandFrame[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<MDMFirmware[]> GetFirmwareListAvailable(string cost)
        {
            try
            {
                MDMFirmware[] result = null;
                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.GetFirmwareListAvailable(out result, UserContext.Token, cost), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<MDMFirmware[]>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<MDMFirmware[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<MDMFirmware> GetFirmware(string fln)
        {
            try
            {
                MDMFirmware result = null;
                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.GetFirmware(out result, UserContext.Token, fln), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<MDMFirmware>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<MDMFirmware>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<ATC_AMM[]> GetATCList()
        {
            try
            {
                ATC_AMM[] result = null;
                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.GetATC(out result, UserContext.Token), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<ATC_AMM[]>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<ATC_AMM[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<SHUCAR_AMM[]> GetSHUCARList()
        {
            try
            {
                SHUCAR_AMM[] result = null;
                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.GetSHUCAR(out result, UserContext.Token), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<SHUCAR_AMM[]>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<SHUCAR_AMM[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<AndroidPackageInfo> GetCurrentAndroidPackageInfo()
        {
            try
            {
                AndroidPackageInfo result = null;
                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.GetCurrentAndroidPackageInfo(out result, UserContext.Token), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<AndroidPackageInfo>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<AndroidPackageInfo>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<AndroidPackage> GetCurrentAndroidPackage()
        {
            try
            {
                AndroidPackage result = null;
                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.GetCurrentAndroidPackage(out result, UserContext.Token), DataOutcomes.NoLogged);

                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<AndroidPackage>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<AndroidPackage>(DataOutcomes.OtherErrors, ex);
            }
        }

        public WebServiceOutcome<MDMCollegamento[]> GetElencoCollegamentiOdierni(IDeviceIdentity identity, bool getLastOnly)
        {
            try
            {
                MDMCollegamento[] result = null;
                string source = ComputeSourceForRequests(identity);

                DataOutcomes outcome = SecureCall<DataOutcomes>(() => Client.GetElencoCollegamentiOdierni(out result, UserContext.Token, identity.Idn, source, null, getLastOnly), DataOutcomes.NoLogged);
                UpdateWebServiceStatus(WebServiceStatus.Online);
                return new WebServiceOutcome<MDMCollegamento[]>(outcome, result);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                return new WebServiceOutcome<MDMCollegamento[]>(DataOutcomes.OtherErrors, ex);
            }
        }

        private string ComputeSourceForRequests(IDeviceIdentity identity)
        {
            bool usePdrAsKUT = identity.Model.Protocol == PROTValues.CTR
                //|| identity.Model.Name == DeviceModelNames.ITRON_CORUS //EX99: uncomment when implemented
                                || (
                                    (identity.Model.Name == DeviceModelNames.METERSIT_DOMUSNEXT_GSM_IEC
                                     || identity.Model.Name == DeviceModelNames.METERSIT_DOMUSNEXT_169_IEC)
                                     && (int)MetersitDomusNextHelper.GetCalibroBySerialNumber(identity.SerialNumber.Value) >= (int)Calibro.G10
                                   );

            return usePdrAsKUT ? identity.MeteringPointID.Value : FormatSerialNumberForRequests(identity);
        }

        private string FormatSerialNumberForRequests(IDeviceIdentity identity)
        {
            string serialNumberForRequest = null;

            if (identity.SerialNumber.Value != null)
            {
                if ((identity.Model.Protocol == PROTValues.DLMS
                    && ((identity.Model.ProtocolVersion & ProtocolVersions.DLMS_ANY_UNITS) != 0)
                    && (identity.Model.CommProfile.Value == CommunicationProfile.PM1 || identity.Model.CommProfile.Value == CommunicationProfile.NBIoT))
                    || (identity.Model.Protocol == PROTValues.DLMS && identity.Model.CommProfile.Value == CommunicationProfile.NBIoT))
                    serialNumberForRequest = string.Format("{0}*{1}", identity.SerialNumber.Value.Substring(0, 3), identity.SerialNumber.Value.Substring(4));
                else
                    serialNumberForRequest = identity.SerialNumber.Value;
            }
            return serialNumberForRequest;
        }

        private TOutcome SecureCall<TOutcome>(Func<TOutcome> webCall, TOutcome outcomeNoLogged) where TOutcome : struct
        {
            try
            {
                TOutcome outcome = webCall();
                if (outcome.Equals(outcomeNoLogged))
                {
                    if (RetrySilentLoginButDontLogoutIfFail())
                        outcome = webCall();
                }

                UpdateWebServiceStatus(WebServiceStatus.Online);

                return outcome;
            }
            catch (Exception ex)
            {
                UpdateWebServiceStatus(WebServiceStatus.Offline);
                throw ex;
            }
        }

        protected virtual void UpdateWebServiceStatus(WebServiceStatus status)
        {
            try
            {
                Status = status;

                if (_mediator != null)
                {
                    _mediator.NotifyColleagues<WebServiceStatus>(status);
                }
            }
            catch
            {
                //intentionally empty
            }
        }

        private static WebServiceStatus _status;

        public WebServiceStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public IUserContext UserContext { get; private set; }
    }
}
