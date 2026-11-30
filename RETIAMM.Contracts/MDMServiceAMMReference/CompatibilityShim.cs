using System;
using System.ServiceModel;
using Binding = System.ServiceModel.Channels.Binding;

namespace RETIAMM.Contracts.MDMServiceAMMReference
{
    public enum DataOutcomes
    {
        Success = 0,
        NoLogged = 1,
        OtherErrors = 4095,
        LimitDownload = 4096,
        FileNoFound = 4097,
        UtenteNonPossiedeCredenziali = 4098,
        SelezionareAziendaDiRiferimento = 4099,
        NoActivateTSMLibrary = 4100,
        NoCreateFileXml = 4101,
    }

    public class AZI_AMM
    {
        public string CODAZI { get; set; } = string.Empty;
        public string DAZ { get; set; } = string.Empty;
        public string DISCO { get; set; } = string.Empty;
        public bool FCO { get; set; }
        public string IDN { get; set; } = string.Empty;
        public string IDNEX { get; set; } = string.Empty;
        public string PATH { get; set; } = string.Empty;
    }

    public class OPE_BASE_AMM
    {
        public string CODOP { get; set; } = string.Empty;
        public string COG { get; set; } = string.Empty;
        public DateTime? DTPSW { get; set; }
        public string EML { get; set; } = string.Empty;
        public string IDN { get; set; } = string.Empty;
        public string KOP { get; set; } = string.Empty;
        public NeutralCulture LNG { get; set; } = NeutralCulture.IT;
        public string NOM { get; set; } = string.Empty;
        public string PSW { get; set; } = string.Empty;
        public string USN { get; set; } = string.Empty;
        public Status FST { get; set; }

        public enum Status { Active = 0, Inactive = 1 }
        public enum NeutralCulture
        {
            IT = 0,
            EN = 1,
            ES = 2,
            Default = 0
        }
    }

    public class OPE_AMM : OPE_BASE_AMM
    {
    }

    public class FLATCFGNEG
    {
        public string IDN { get; set; } = string.Empty;
        public string PAR { get; set; } = string.Empty;
        public string VAL { get; set; } = string.Empty;
    }

    public class LoginInfo
    {
        public string EncryptedValue { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
        public string Idn { get; set; } = string.Empty;
        public LoginMode Mode { get; set; }
        public string TokenDate { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }

    public enum LoginMode
    {
        ByPassword = 0,
        ByBarcode = 1,
    }

    public enum LibraryMode
    {
        HandHeldTerminal = 0,
        MobileTerminal = 1,
    }

    public enum LoginOutcomes
    {
        Success = 0,
        SuccessAndMustChangePassword = 1,
        WrongCredentials = 2,
        WrongLoginInfo = 3,
        AccessDenied = 4,
        PasswordExpired = 5,
        OtherErrors = 4095,
    }

    public class UserAuthenticationResult
    {
        public OPE_AMM Operator { get; set; } = new OPE_AMM();
        public LoginOutcomes Outcome { get; set; }
        public string Token { get; set; } = string.Empty;
    }

    public class MDMKey
    {
        public string CODUTE { get; set; } = string.Empty;
        public string DISCO { get; set; } = string.Empty;
        public string IDTLT { get; set; } = string.Empty;
        public string KEY_BROADCAST { get; set; } = string.Empty;
        public string KEY_GARANTE { get; set; } = string.Empty;
        public string KEY_INSTALLER { get; set; } = string.Empty;
        public string KEY_MANAGEMENT { get; set; } = string.Empty;
        public string KEY_NETWORK { get; set; } = string.Empty;
        public int PROF { get; set; }
        public string PROFSTR { get; set; } = string.Empty;
        public string PSW0 { get; set; } = string.Empty;
        public string PSW1 { get; set; } = string.Empty;
        public DateTime UPD { get; set; }
        public string UPS { get; set; } = string.Empty;
        public int? USN0 { get; set; }
        public string USN0STR { get; set; } = string.Empty;
        public int? USN1 { get; set; }
        public string USN1STR { get; set; } = string.Empty;
    }

    public enum BookMarks : int
    {
        None = 0,
    }

    public enum GravitaRDB : int
    {
        None = 0,
    }

    public enum CommunicationMode : int
    {
        Undefined = 0,
        GSM = 1,
        PLC = 2,
        RF = 3,
    }

    public class MDMCollegamento
    {
        public BookMarks? BookMark { get; set; }
        public string AvanzamentoDownload { get; set; } = string.Empty;
        public string Azienda { get; set; } = string.Empty;
        public double? BatteriaCorrettore { get; set; }
        public double? BatteriaDataLogger { get; set; }
        public double? BatteriaModem { get; set; }
        public string CAP { get; set; } = string.Empty;
        public string Citta { get; set; } = string.Empty;
        public double? ClockDisplacement { get; set; }
        public string CodUser { get; set; } = string.Empty;
        public string Costruttore { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public string DescrizionePdr { get; set; } = string.Empty;
        public string DiagnosticFlags { get; set; } = string.Empty;
        public string DiagnosticFlagsStr { get; set; } = string.Empty;
        public int? Durata { get; set; }
        public GravitaRDB Gravita { get; set; }
        public string IDNEX { get; set; } = string.Empty;
        public int IDRDB { get; set; }
        public string Indirizzo { get; set; } = string.Empty;
        public string MCI { get; set; } = string.Empty;
        public CommunicationMode? ModoComunicazione { get; set; }
        public string Provincia { get; set; } = string.Empty;
        public string RUO { get; set; } = string.Empty;
        public double? RxBytes { get; set; }
        public double? RxPackets { get; set; }
        public double? Segnale { get; set; }
        public double? Segnale2 { get; set; }
        public string Sorgente { get; set; } = string.Empty;
        public string Stato { get; set; } = string.Empty;
        public string StatoValue { get; set; } = string.Empty;
        public double? TxBytes { get; set; }
        public double? TxPackets { get; set; }
        public string VersioneFirmware { get; set; } = string.Empty;
    }

    public class ATC_AMM
    {
        public string CODATC { get; set; } = string.Empty;
        public string DESCRIZIONE { get; set; } = string.Empty;
        public string IDN { get; set; } = string.Empty;
        public string KATC { get; set; } = string.Empty;
        public string DESA { get; set; } = string.Empty;
        public int TATC { get; set; }
    }

    public class SHUCAR_AMM
    {
        public string CODGE { get; set; } = string.Empty;
        public string DESCRIZIONE { get; set; } = string.Empty;
        public string IDN { get; set; } = string.Empty;
        public int COST { get; set; }
        public string IDCARSH { get; set; } = string.Empty;
        public string DESS { get; set; } = string.Empty;
    }

    public class PreProtectedManagementCommandFrame
    {
        public string Frame { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public byte[] Command { get; set; } = Array.Empty<byte>();
        public uint IndexFC { get; set; }
    }

    public class AndroidPackageInfo
    {
        public string Filename { get; set; } = string.Empty;
        public string FileVersion { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Package { get; set; } = string.Empty;
    }

    public class AndroidPackage : AndroidPackageInfo
    {
    }

    public class MDMFirmware
    {
        public string FileName { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string COST { get; set; } = string.Empty;
        public string CIA { get; set; } = string.Empty;
        public string DFR { get; set; } = string.Empty;
        public string FID { get; set; } = string.Empty;
        public string VF { get; set; } = string.Empty;
        public byte[] DAT { get; set; } = Array.Empty<byte>();
    }

    public enum CommandSource : int
    {
        External = 0,
        Internal = 1
    }

    public interface IMDMServiceAMM
    {
        DataOutcomes GetAZIItems(out AZI_AMM[] items, string apikey);
        DataOutcomes GetOPEItems(out OPE_AMM[] items, string apikey);
        DataOutcomes GetFlatCFGItems(out FLATCFGNEG[] items, string apikey);
        DataOutcomes CheckTSMLibrary(out bool? isActIDValid, string apikey, LibraryMode mode, byte[] nodeId, byte[] activationKey);
        DataOutcomes ActivateTSMLibrary(out byte[] activationKey, string apikey, LibraryMode mode, byte[] nodeId, string nodeInfo, string descrEsito);
        DataOutcomes RevokeTSMLibrary(string apikey, LibraryMode mode, byte[] nodeId, byte[] activationKey, string descrEsito);
        DataOutcomes GetTokenDate(out string tokenDate);
        LoginOutcomes Login(out UserAuthenticationResult authResult, LoginInfo loginInfo);
        DataOutcomes GetSecurityKeys(out MDMKey[] keys, string token, string idn, string idtlt, string modelName, string profile);
        DataOutcomes GetSecurityKeysNew(out MDMKey[] keys, string token, string idn, string idtlt, string modelName, string profile);
        DataOutcomes SetOfflineManagementFrameCounter(string token, string serialNumber, uint lastFrameCounter);
        DataOutcomes BuildPreProtectedManagementCommand(out PreProtectedManagementCommandFrame[] result, string token, PreProtected_EnableFWImageTransfer request);
        DataOutcomes GetFirmwareListAvailable(out MDMFirmware[] result, string token, string cost);
        DataOutcomes GetFirmware(out MDMFirmware result, string token, string fln);
        DataOutcomes GetATC(out ATC_AMM[] result, string token);
        DataOutcomes GetSHUCAR(out SHUCAR_AMM[] result, string token);
        DataOutcomes GetCurrentAndroidPackageInfo(out AndroidPackageInfo result, string token);
        DataOutcomes GetCurrentAndroidPackage(out AndroidPackage result, string token);
        DataOutcomes GetElencoCollegamentiOdierni(out MDMCollegamento[] result, string token, string idn, string source, string rdb, bool getLastOnly);
    }

    public class MDMServiceAMMClient : ClientBase<IMDMServiceAMM>, IMDMServiceAMM
    {
        public MDMServiceAMMClient() { }
        public MDMServiceAMMClient(Binding binding, EndpointAddress remoteAddress) : base(binding, remoteAddress) { }
        public DataOutcomes GetAZIItems(out AZI_AMM[] items, string apikey) => throw new NotImplementedException();
        public DataOutcomes GetOPEItems(out OPE_AMM[] items, string apikey) => throw new NotImplementedException();
        public DataOutcomes GetFlatCFGItems(out FLATCFGNEG[] items, string apikey) => throw new NotImplementedException();
        public DataOutcomes CheckTSMLibrary(out bool? isActIDValid, string apikey, LibraryMode mode, byte[] nodeId, byte[] activationKey) => throw new NotImplementedException();
        public DataOutcomes ActivateTSMLibrary(out byte[] activationKey, string apikey, LibraryMode mode, byte[] nodeId, string nodeInfo, string descrEsito) => throw new NotImplementedException();
        public DataOutcomes RevokeTSMLibrary(string apikey, LibraryMode mode, byte[] nodeId, byte[] activationKey, string descrEsito) => throw new NotImplementedException();
        public DataOutcomes GetTokenDate(out string tokenDate) => throw new NotImplementedException();
        public LoginOutcomes Login(out UserAuthenticationResult authResult, LoginInfo loginInfo) => throw new NotImplementedException();
        public DataOutcomes GetSecurityKeys(out MDMKey[] keys, string token, string idn, string idtlt, string modelName, string profile) => throw new NotImplementedException();
        public DataOutcomes GetSecurityKeysNew(out MDMKey[] keys, string token, string idn, string idtlt, string modelName, string profile) => throw new NotImplementedException();
        public DataOutcomes SetOfflineManagementFrameCounter(string token, string serialNumber, uint lastFrameCounter) => throw new NotImplementedException();
        public DataOutcomes BuildPreProtectedManagementCommand(out PreProtectedManagementCommandFrame[] result, string token, PreProtected_EnableFWImageTransfer request) => throw new NotImplementedException();
        public DataOutcomes GetFirmwareListAvailable(out MDMFirmware[] result, string token, string cost) => throw new NotImplementedException();
        public DataOutcomes GetFirmware(out MDMFirmware result, string token, string fln) => throw new NotImplementedException();
        public DataOutcomes GetATC(out ATC_AMM[] result, string token) => throw new NotImplementedException();
        public DataOutcomes GetSHUCAR(out SHUCAR_AMM[] result, string token) => throw new NotImplementedException();
        public DataOutcomes GetCurrentAndroidPackageInfo(out AndroidPackageInfo result, string token) => throw new NotImplementedException();
        public DataOutcomes GetCurrentAndroidPackage(out AndroidPackage result, string token) => throw new NotImplementedException();
        public DataOutcomes GetElencoCollegamentiOdierni(out MDMCollegamento[] result, string token, string idn, string source, string rdb, bool getLastOnly) => throw new NotImplementedException();
    }

    public class PreProtected_EnableFWImageTransfer
    {
        public DateTime ActivationDate { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string IDTLT { get; set; } = string.Empty;
        public CommandSource TipoComando { get; set; }
    }
}
