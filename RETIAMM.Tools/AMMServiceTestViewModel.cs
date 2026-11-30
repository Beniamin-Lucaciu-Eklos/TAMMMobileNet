using DBEnum;
using RETIAMM.BL.Devices.Models;
using RETIAMM.BL.Services;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Common.Security;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.Tools.CustomUI;
using RETIAMM.Tools.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Tools
{
    public class AMMServiceTestViewModel : ViewModelBase
    {
        private UserContext _userContext;

        public AMMServiceTestViewModel() :
            base(null, "AMMServiceTest", false)
        {
            Initialize();
            Bind();

            CreateCommands();
        }

        private void Initialize()
        {
            _userContext = new UserContext();
            WSAddress = new ValueInfo<string>(this, "WSAddress");
            Idn = new ValueInfo<string>(this, "Idn");
            User = new ValueInfo<string>(this, "User");
            Password = new ValueInfo<string>(this, "Password");
            SelectedModel = new ValueInfo<KVPair<DeviceModelNames, string>>(this, "SelectedModel");
            LoadDemographicsData();
            SerialNumber = new ValueInfo<string>(this, "SerialNumber");
            PDR = new ValueInfo<string>(this, "PDR");
            LogResult = new ValueInfo<string>(this, "LogResult");
        }

        private void LoadDemographicsData()
        {
            var modelDataSource = DBEnum<DeviceModelNames>.GetConstants()
                .Select(x => new KVPair<DeviceModelNames, string>(x, x.ToString()));

            ModelDataSource = new ObservableCollectionEx<KVPair<DeviceModelNames, string>>(modelDataSource);
        }

        private void Bind()
        {
            SelectedModel.SetValue(ModelDataSource.FirstOrDefault());

#if DEBUG
            Idn.SetValue("0AF");
            User.SetValue("tamm");
            Password.SetValue("1a2s3d4F?");
            WSAddress.SetValue(@"http://retiammdev.terranovasoftware.eu:5080/TNV318709CAF10D8392/RetiMDM.DSL.MDMServiceAMM.svc");
#endif
        }

        public IAMMServiceProxy CreateAMMService()
        {
            IAMMServiceProxy svcAMM = new AMMServiceProxy(_userContext, WSAddress.Value, null);
            return svcAMM;
        }

        private DeviceIdentity GetDeviceIdentity()
        {
            IDeviceModel model = KnownDeviceModels.Instance.GetKnownDeviceModel(SelectedModel.Value.Key);
            DeviceKeys defaultKeys = DeviceKeys.Create(model);

            DeviceIdentity identity = new DeviceIdentity(Idn.Value, model);
            identity.Keys.GetValuesFrom(defaultKeys);
            identity.SerialNumber.SetValue(SerialNumber.Value);
            identity.MeteringPointID.SetValue(PDR.Value);
            return identity;
        }

        private void DownloadDeviceKeys()
        {
            Logger log = new Logger("Download Device Keys", LogResult);
            try
            {
                log.Flush();

                var identity = GetDeviceIdentity();
                using (IAMMServiceProxy svcAMM = CreateAMMService())
                {
                    LoginToWebService(svcAMM);

                    DownloadDeviceKeysFromServerTask tGetKeys = new DownloadDeviceKeysFromServerTask(svcAMM, identity);

                    var result = ProgressDialog.Execute("Synchronization", tGetKeys);
                    if (result.Exception != null)
                        throw result.Exception;

                    var securityKeys = result.Outcome.Result;
                    bool isContinue = true;

                    if (result.Outcome.Outcome == DataOutcomes.Success)
                    {
                        if (securityKeys.Keys == null)
                        {
                           log.AppendLine("No Device Key Obtained");
                            isContinue = false;
                        }
                    }
                    else
                    {
                        string errorMessage = result.Outcome.Exception != null
                                                ? result.Outcome.Exception.Message
                                                : "RESPONSE: " + result.Outcome.Outcome.ToString();
                        throw new InvalidOperationException(errorMessage);
                    }

                    if (isContinue)
                    {
                        log.AppendLine("WSKeys:");
                        foreach (var wsKey in securityKeys.WSKeys)
                        {
                            log.AppendLine("WSKey:")
                                .AppendFormatLine("CODUTE:{0}", wsKey.CODUTE)
                                .AppendFormatLine("DISCO: {0}", wsKey.DISCO)
                                .AppendFormatLine("IDTLT: {0}", wsKey.IDTLT)
                                .AppendFormatLine("KEY_BROADCAST: {0}", wsKey.KEY_BROADCAST)
                                .AppendFormatLine("KEY_GARANTE: {0}", wsKey.KEY_GARANTE)
                                .AppendFormatLine("KEY_INSTALLER: {0}", wsKey.KEY_INSTALLER)
                                .AppendFormatLine("KEY_MANAGEMENT: {0}", wsKey.KEY_MANAGEMENT)
                                .AppendFormatLine("KEY_NETWORK: {0}", wsKey.KEY_NETWORK)
                                .AppendFormatLine("PROF: {0}", wsKey.PROF)
                                .AppendFormatLine("PSW0: {0}", wsKey.PSW0)
                                .AppendFormatLine("PSW1: {0}", wsKey.PSW1)
                                .AppendFormatLine("UPD: {0}", wsKey.UPD)
                                .AppendFormatLine("UPS: {0}", wsKey.UPS)
                                .AppendFormatLine("USN0: {0}", wsKey.USN0)
                                .AppendFormatLine("USN0STR: {0}", wsKey.USN0STR)
                                .AppendFormatLine("USN1: {0}", wsKey.USN1)
                                .AppendFormatLine("USN1STR: {0}", wsKey.USN1STR);

                            if (securityKeys.WSKeys.Length > 1)
                                log.AppendSeparatorLine();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.SetError(ex);
            }
            finally
            {
                log.FlushComplete();
            }
        }

        private void RetrieveLastConnectionToSAC()
        {
            Logger log = new Logger("Retrieve Last Connection To SAC", LogResult);
            try
            {
                log.Flush();

                var identity = GetDeviceIdentity();
                using (IAMMServiceProxy svcAMM = CreateAMMService())
                {
                    LoginToWebService(svcAMM);
                    SacCommunicationTestTask tSacCommunicationTest = new SacCommunicationTestTask(svcAMM, identity);

                    var result = ProgressDialog.Execute("Synchronization", tSacCommunicationTest);
                    if (result.Exception != null)
                        throw result.Exception;

                    if (result.Outcome.Outcome != DataOutcomes.Success)
                    {
                        string errorMessage = result.Outcome.Exception != null ? result.Outcome.Exception.Message : result.Outcome.Outcome.ToString();
                        throw new InvalidOperationException(errorMessage);
                    }

                    MDMCollegamento[] lastConnections = result.Outcome.Result;

                    if (lastConnections == null || lastConnections.Length == 0)
                        throw new InvalidOperationException("No Data Obtained");

                    var lastConnection = lastConnections.Last();

                    log.AppendFormatLine("AvanzamentoDownload: {0}", lastConnection.AvanzamentoDownload)
                        .AppendFormatLine("Azienda: {0}", lastConnection.Azienda)
                        .AppendFormatLine("BatteriaCorrettore: {0}", lastConnection.BatteriaCorrettore)
                        .AppendFormatLine("BatteriaDataLogger: {0}", lastConnection.BatteriaDataLogger)
                        .AppendFormatLine("BatteriaModem: {0}", lastConnection.BatteriaModem)
                        .AppendFormatLine("BookMark: {0}", lastConnection.BookMark)
                        .AppendFormatLine("CAP: {0}", lastConnection.CAP)
                        .AppendFormatLine("Citta: {0}", lastConnection.Citta)
                        .AppendFormatLine("ClockDisplacement: {0}", lastConnection.ClockDisplacement)
                        .AppendFormatLine("CodUser: {0}", lastConnection.CodUser)
                        .AppendFormatLine("Costruttore: {0}", lastConnection.Costruttore)
                        .AppendFormatLine("Data: {0}", lastConnection.Data)
                        .AppendFormatLine("DescrizionePdr: {0}", lastConnection.DescrizionePdr)
                        .AppendFormatLine("DiagnosticFlags: {0}", lastConnection.DiagnosticFlags)
                        .AppendFormatLine("Durata: {0}", lastConnection.Durata)
                        .AppendFormatLine("Gravita: {0}", lastConnection.Gravita)
                        .AppendFormatLine("IDNEX: {0}", lastConnection.IDNEX)
                        .AppendFormatLine("IDRDB: {0}", lastConnection.IDRDB)
                        .AppendFormatLine("Indirizzo: {0}", lastConnection.Indirizzo)
                        .AppendFormatLine("MCI: {0}", lastConnection.MCI)
                        .AppendFormatLine("ModoComunicazione: {0}", lastConnection.ModoComunicazione)
                        .AppendFormatLine("Provincia: {0}", lastConnection.Provincia)
                        .AppendFormatLine("RUO: {0}", lastConnection.RUO)
                        .AppendFormatLine("RxBytes: {0}", lastConnection.RxBytes)
                        .AppendFormatLine("RxPackets: {0}", lastConnection.RxPackets)
                        .AppendFormatLine("Segnale: {0}", lastConnection.Segnale)
                        .AppendFormatLine("Sorgente: {0}", lastConnection.Sorgente)
                        .AppendFormatLine("Stato: {0}", lastConnection.Stato)
                        .AppendFormatLine("StatoValue: {0}", lastConnection.StatoValue)
                        .AppendFormatLine("TxBytes: {0}", lastConnection.TxBytes)
                        .AppendFormatLine("TxPackets: {0}", lastConnection.TxPackets)
                        .AppendFormatLine("VersioneFirmware: {0}", lastConnection.VersioneFirmware);
                }
            }
            catch (Exception ex)
            {
                log.SetError(ex);
            }
            finally
            {
                log.FlushComplete();
            }
        }

        private void LoginToWebService(IAMMServiceProxy svcAMM)
        {
            LoginToWebServiceTask tLoginToWs = new LoginToWebServiceTask(svcAMM, Idn.Value, User.Value, Password.Value);
            var result = ProgressDialog.Execute("Login to WebService", tLoginToWs);
            if (result.Exception != null)
                throw result.Exception;

            if (result.Outcome.Exception != null)
                throw result.Outcome.Exception;

            if (result.Outcome.Result.Outcome != LoginOutcomesExtended.Success
                && result.Outcome.Result.Outcome != LoginOutcomesExtended.SuccessAndMustChangePassword)
            {
                string message = result.Outcome.Exception != null ? result.Outcome.Exception.Message : result.Outcome.Result.Outcome.ToString();
                throw new InvalidOperationException("Login to web service failed - " + message);
            }
        }

        public ValueInfo<string> WSAddress { get; protected set; }

        public ValueInfo<string> Idn { get; protected set; }

        public ValueInfo<string> User { get; protected set; }

        public ValueInfo<string> Password { get; protected set; }

        public ValueInfo<KVPair<DeviceModelNames, string>> SelectedModel { get; private set; }

        public ObservableCollectionEx<KVPair<DeviceModelNames, string>> ModelDataSource { get; private set; }

        public ValueInfo<string> SerialNumber { get; protected set; }

        public ValueInfo<string> PDR { get; protected set; }

        public ValueInfo<string> LogResult { get; protected set; }

        public RelayCommand DownloadDeviceKeysCommand { get; protected set; }

        public RelayCommand RetrieveLastConnectionToSACCommand { get; protected set; }

        private void CreateCommands()
        {
            DownloadDeviceKeysCommand = new RelayCommand(() => DownloadDeviceKeys());
            RetrieveLastConnectionToSACCommand = new RelayCommand(() => RetrieveLastConnectionToSAC());
        }
    }
}
