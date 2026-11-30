using System;
using System.Collections.Generic;
using System.Globalization;
using RETIAMM.Comm.Ctr.HAL.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.HAL.Protocols
{
    public enum SRDestination
    {
        Reading = 'R',
        Trace = 'T',
        Event = 'E'
    };

    public enum CTRObj : ushort
    {
        Undefined = 0x0,

        // Serial number
        CCCode = 0x0901,

        // Portata alle condizioni di misura
        Qm = 0x0100,
        Qm_15 = 0x0101,
        Qm_1h = 0x0102,
        Qmc = 0x0103,

        // Volume alle condizioni di misura
        Vm_g = 0x0113,
        Vm_m = 0x0114,
        Vm_1y = 0x0115,

        // Portata alle condizioni termodinamiche di riferimento
        Qb = 0x0120,
        Qb_15 = 0x0121,
        Qb_h = 0x0122,
        Qbc = 0x0123,

        // Volume alle condizioni termodinamiche di riferimento
        Vb_g = 0x0133,
        Vb_m = 0x0134,
        Vb_y = 0x0135,

        // Portata convenzionale alle condizioni di misura minima
        Qcm_min_15 = 0x0161,
        Qcm_min_h = 0x0162,
        Qcm_min_g = 0x0163,
        Qcm_min_m = 0x0164,

        // Portata convenzionale alle condizioni termodinamiche di riferimento minima
        Qbc_min_15 = 0x0171,
        Qbc_min_h = 0x0172,
        Qbc_min_g = 0x0173,
        Qbc_min_m = 0x0174,

        // Portata convenzionale alle condizioni di misura massima
        Qcm_max_15 = 0x0191,
        Qcm_max_h = 0x0192,
        Qcm_max_g = 0x0193,
        Qcm_max_m = 0x0194,

        // Portata convenzionale alle condizioni termodinamiche di riferimento massima
        Qbc_max_15 = 0x01A1,
        Qbc_max_h = 0x01A2,
        Qbc_max_g = 0x01A3,
        Qbc_max_m = 0x01A4,
        Qbc_max_pf = 0x01A5,
        Qbc_max_pfpre = 0x01A6,

        // Portata oraria contrattuale
        Qcontr = 0x01C2,

        // Portata oraria nominale impianto
        Qnom_min = 0x01C3,
        Qnom_max = 0x01C4,

        // Volume contrattuale
        Vcontr_g = 0x01D3,
        Vcontr_m = 0x01D4,
        Vcontr_y = 0x01D5,

        // Volume prelevabile
        Vpre_g = 0x01E3,
        Vpre_m = 0x01E4,
        Vpre_y = 0x01E5,

        // Volume alle condizioni di misura in errore
        Ve_15 = 0x01F1,
        Ve_g = 0x01F2,
        Ve_m = 0x01F3,
        Ve_y = 0x01F4,
        Ve_pre = 0x01F5,

        // Volume alle condizioni termodinamiche di riferimento in errore
        //Vbe_g = 0x1F7,  //Per Alfa Centauri

        // Totalizzatore volumi alle condizioni di misura
        Tot_Vm = 0x0200,
        Tot_Vm_15 = 0x0201,
        Tot_Vm_h = 0x0202,
        Tot_Vm_g = 0x0203,
        Tot_Vm_m = 0x0204,
        Tot_Vm_y = 0x0205,
        Tot_Vm_pf = 0x0206,

        // Totalizzatore Volumi alle condizioni termodinamiche di riferimento
        Tot_Vb = 0x0210,
        Tot_Vb_15 = 0x0211,
        Tot_Vb_h = 0x0212,
        Tot_Vb_g = 0x0213,
        Tot_Vb_m = 0x0214,
        Tot_Vb_y = 0x0215,
        Tot_Vb_pf = 0x0216,

        // Totalizzatore volumi alle condizioni di misura in condizione di allarme
        Tot_Vme = 0x0230,
        Tot_Vme_15 = 0x0231,
        Tot_Vme_h = 0x0232,
        Tot_Vme_g = 0x0233,
        Tot_Vme_m = 0x0234,
        Tot_Vme_y = 0x0235,
        Tot_Vme_pf = 0x0236,
        Tot_Vme_f1 = 0x0237,
        Tot_Vme_f2 = 0x0238,
        Tot_Vme_f3 = 0x0239,
        Tot_Vme_pf_f1 = 0x023A,
        Tot_Vme_pf_f2 = 0x023B,
        Tot_Vme_pf_f3 = 0x023C,

        // Totalizzatore volumi alle condizioni termodinamiche di riferimento in condizione di allarme
        Tot_Vbe = 0x0240,
        Tot_Vbe_15 = 0x0241,
        Tot_Vbe_h = 0x0242,
        Tot_Vbe_g = 0x0243,
        Tot_Vbe_m = 0x0244,
        Tot_Vbe_y = 0x0245,
        Tot_Vbe_pf = 0x0246,

        // Totalizzatore volumi alle condizioni termodinamiche di riferimento di fascia
        Tot_Vcor_f1 = 0x0250,
        Tot_Vcor_f2 = 0x0251,
        Tot_Vcor_f3 = 0x0252,
        Tot_Vpre_f1 = 0x0253,
        Tot_Vpre_f2 = 0x0254,
        Tot_Vpre_f3 = 0x0255,
        Tot_Ve_f1 = 0x0256,
        Tot_Ve_f2 = 0x0257,
        Tot_Ve_f3 = 0x0258,
        Tot_Vep_f1 = 0x0259,
        Tot_Vep_f2 = 0x025A,
        Tot_Vep_f3 = 0x025B,

        // Registri Energia
        E = 0x0300,
        E_15 = 0x0301,
        E_h = 0x0302,
        E_g = 0x0303,
        E_m = 0x0304,
        E_y = 0x0305,

        // Totalizzatore energia
        Tot_E = 0x0310,
        Tot_E_15 = 0x0311,
        Tot_E_h = 0x0312,
        Tot_E_g = 0x0313,
        Tot_E_m = 0x0314,
        Tot_E_y = 0x0315,
        Tot_E_pf = 0x0316,

        //Pressioni
        P = 0x0400,
        P_15 = 0x0401,
        P_h = 0x0402,
        Pref_all = 0x0490,
        Pb = 0x0491,
        Ppcs = 0x492,
        Pro = 0x493,
        Pris = 0x0494,
        Ppre = 0x495,

        //Temperature
        T = 0x0700,
        T_15 = 0x0701,
        T_h = 0x0702,
        Tref_all = 0x7B0,
        Tb = 0x07B1,
        Tpcs = 0x07B2,
        Tcb = 0x07B3,
        Tro = 0x7B4,
        Tris = 0x07B5,
        Tpre = 0x07B6,

        ClockLongFormat = 0x0800,
        ShiftClock = 0x0812,
        OFG = 0x0813,
        DayLightSaving = 0x0820,

        ALL_PA = 0x0900,
        // CCODE = 0x0901,
        VF = 0x0904,
        CAP = 0x0905,
        EMSize = 0x0911,
        NSA = 0x0920,

        IdentifSW = 0x0925,

        VFM = 0x0930,
        VFA = 0x0931,

        Indirizzo = 0x0940,

        PADL = 0x0950,

        //Conversione dei volumi
        Z_i = 0x0A16,
        RELDENSITY = 0x0A36,
        AIRDENSITY = 0x0A46,
        GASDENSITY = 0x0A56,

        FormuleCalcVol = 0x0AB4,

        //Analisi gas
        H2C = 0x0AC0,
        COC = 0x0AC1,
        CH4C = 0x0AC2,
        N2C = 0x0AC3,
        CO2C = 0x0AC4,
        Zb_i = 0x0AC7, //Non esiste per le versioni di CTR precedeti alla V8
        PCS_i_V2 = 0x0B16,
        PCS_i_V8 = 0x0AC8,

        Pdr = 0x0C00,

        An_CONT = 0x0C20,
        An_CORR = 0x0C21,

        Password00 = 0x0D01,
        Password01 = 0x0D02,
        Password02 = 0x0D03,
        Password03 = 0x0D04,
        Password04 = 0x0D05,
        Password05 = 0x0D06,
        Password06 = 0x0D07,
        Password07 = 0x0D08,
        Password08 = 0x0D09,
        Password09 = 0x0D0A,
        Password10 = 0x0D11,
        Password11 = 0x0D12,
        Password12 = 0x0D13,
        Password13 = 0x0D14,
        Password14 = 0x0D15,
        Password15 = 0x0D16,
        Password16 = 0x0D17,
        Password17 = 0x0D18,
        Password18 = 0x0D19,
        Password19 = 0x0D1A,
        Password20 = 0x0D21,
        Password21 = 0x0D22,
        Password22 = 0x0D23,
        Password23 = 0x0D24,
        Password24 = 0x0D25,
        Password25 = 0x0D26,
        Password26 = 0x0D27,
        Password27 = 0x0D28,
        Password28 = 0x0D29,
        Password29 = 0x0D2A,
        Password30 = 0x0D31,
        Password31 = 0x0D32,
        Password32 = 0x0D33,
        Password33 = 0x0D34,
        Password34 = 0x0D35,
        Password35 = 0x0D36,
        Password36 = 0x0D37,
        Password37 = 0x0D38,
        Password38 = 0x0D39,
        Password39 = 0x0D3A,
        Password40 = 0x0D41,
        Password41 = 0x0D42,
        Password42 = 0x0D43,
        Password43 = 0x0D44,
        Password44 = 0x0D45,
        Password45 = 0x0D46,
        Password46 = 0x0D47,
        Password47 = 0x0D48,
        Password48 = 0x0D49,
        Password49 = 0x0D4A,

        Pin_DCE1 = 0x0D71,
        Pin_DCE2 = 0x0D72,
        Pin_DCE3 = 0x0D73,
        Pin_DCE4 = 0x0D74,

        KeyC_0 = 0x0D81,
        KeyC_1 = 0x0D82,
        KeyC_2 = 0x0D83,
        KeyC_3 = 0x0D84,
        KeyC_4 = 0x0D85,

        StatoSigilli = 0x0D90,

        //Categoria comunicazione
        InboundDataCommunicationParameters = 0xE01,
        InboundSMSCommunicationParameters = 0xE02,
        CallDataCenterForDataStrategy = 0xE11,
        SendSmsToDataCenterStrategy = 0xE12,

        RifTelServer1 = 0x0E21,
        RifTelServer2 = 0x0E22,
        RifTelServer3 = 0x0E23,
        RifTelServer4 = 0x0E24,

        RifTelSAC1 = 0x0E31,
        RifTelSAC2 = 0x0E32,
        RifTelSAC3 = 0x0E33,
        RifTelSAC4 = 0x0E34,
        RifTelSAC5 = 0x0E35,
        RifTelSAC6 = 0x0E36,
        RifTelSAC7 = 0x0E37,
        RifTelSAC8 = 0x0E38,

        //CfgFinestre
        WakeUp = 0x0E70,

        TOSes_0 = 0xE91,
        StatoComunicazione = 0xEF0,
        ModemStatus = 0xA004,
        GSM1 = 0x0EC0,

        CfgSpontanee0 = 0x0ED0,
        CfgSpontanee1 = 0x0ED1,
        CfgSpontanee2 = 0x0ED2,

        GRPS_DCE1 = 0x0EE1,
        GRPS_DCE2 = 0x0EE2,

        BatterieAutonomiaResidua = 0xF50,
        BatterieOreUtilizzo = 0xF51,
        SostituzioneBatterie = 0x110A,      //da ver. 8
        SostituzioneBatterieXpPf = 0x111A,

        //Event
        Eventi = 0x1001,
        EventiA = 0x1002,
        EventiT = 0x1003,
        NEM = 0x1010,

        ResetCodaEventi = 0x1100,
        SetClock = 0x1101,
        SetConfigurationStatus = 0x1102,
        SetPassword = 0x1105,
        DisattivaSigilli = 0x1106,
        AttivaSigilli = 0x1107,
        ResetDiagnosticaV2 = 0x1109,
        ProgTarif = 0x110B,
        ModKeyC = 0x110D,

        ForceCall = 0x1117,


        VisualizzaStampaMessaggio = 0x1112,

        //Descritto in appendice B al CTRV20 def 5-2013
        ValveCommand = 0x1120,
        //Descritto in appendice B al CTRV20 def 5-2013
        F_PDL = 0x1130,

        StatoDispositivo = 0x1200,
        StatoValvola = 0x1202,
        DiagCorrente = 0x1220,
        Diagnostica = 0x1263,

        //Output digitali
        Conf_DO_1 = 0x1341,
        Conf_DO_2 = 0x1342,
        Conf_DO_3 = 0x1343,
        Conf_DO_4 = 0x1344,
        Conf_DO_5 = 0x1345,
        Conf_DO_6 = 0x1346,
        Conf_DO_7 = 0x1347,
        Conf_DO_8 = 0x1348,

        //Peso impulsi
        Imp_Vm = 0x1371,
        Imp_Vbs = 0x1372,

        PeriodoFatturaz = 0x1702,
        Custom81A0Object = 0x81A0,
        Custom81B0Object = 0x81B0,
        Custom91A0Object = 0x91A0,
        Custom9700Object = 0x9700, //Disco per apparati Fiorentini 
        CustomA001Object = 0xA001, //DiagP per apparati Fiorentini
        CustomA006Object = 0xA006, // CCID per apparati Fiorentini
        CustomA007Object = 0xA007, // CCID per apparati Fiorentini
        FiotecFSostSens = 0x9133,
        PGV = 0x953,
        FiotecMatricolaDCE = 0xA008,
    };

    // tipologia di valori associata all'oggetto
    public enum CTRObjType
    {
        SingleVal,                  // solo valore
        SingleVal_HM,               // valore + ora (tipo massimo o minimo giornaliero)
        SingleVal_DHM,              // valore + giorno e ora (tipo massimo o minimo mensile)
        SingleVal_mDHM,             // valore + mese, giorno e ora (tipo massimo o minimo annuale)
        SingleVal_MDMD,             // valore + mese e giorno (di start) + mese e giorno (di end)
        Time_MdsWithoutQlf,         // mese, giorno e secondi
        ByteCoupleWithQlf,
        ObjectIDName,               // formato classico di un object ID
        MeterInfoType,
        EventInfoType,
        AlarmEventType,
        TriggerEventType,
        Voluntary,
        RifTelServerValue,
        RifTelSACValue,
        SingleByte,
        WakeUpValue,
        PeriodoFatturazValue,
        PasswordValue,
        Octet,
        VisualizzaStampaMessaggioValue,
        //SingleVal_NH,       // valore + numero ore 
        DOValue,
        IdSigillo_ore,
        SingleHexVal,
        KEY_MANAGEMENT,
        Bin2x,
        Bin1Bin1Bin1Bin1x,
        Bin3Bin3,
        ValuesArray,

        //Descritto in appendice B al CTRV20 def 5-2013
        ValveCommand,   //1+1+5+5++1+3

        GRPS_DCE
    };

    public enum Sigilli : byte
    {
        // V8
        ActivateAll = 0,
        EventRegisterReset = 1,
        FactoryConfigReset = 2,
        DefaultConfigReset = 3,
        StateChange = 4,
        VolumeConversionParamsChange = 9,
        AnalysisParamsChange = 10,
        SoftwareDownload = 11,
        ResetPasswordToDefault = 12,
        FioTecTaraturaESostituzioneModuli = 13,
        Ecor4TotVm = 14,
        SetAllToDefault = 15,

        //V2
        DatabaseReset_V2 = 2,
        EventRegisterReset_V2 = 1,
        ResetPasswordToDefault_V2 = 3,
        StateChange_V2 = 4,
        DateTimeTeleConfiguration_V2 = 8,
        CorrectionTeleConfiguration_V2 = 9,
        AnalysisParamsChange_V2 = 10,
        ValveConfig = 5
    }

    /// <summary>
    /// Classe di supporto con le proprieta' di un singolo oggetto del protocollo CTR
    /// necessarie per l'estrazione e la memorizzazione del relativo valore
    /// </summary>
    public class CTRObjProps
    {
        //public SRDestination type { get; private set; } // tipo destinazione in StrategyResult
        public CTRObjType valType { get; private set; }  // tipo di dati dell'oggetto
        public int valLength { get; private set; }      // lungh. attributi val/def (byte)
        public OutType destNameCode { get; private set; }   // codifica nome in StartegyResult
        // ...........

        public CTRObjProps(CTRObjType ValObjT, int valL, OutType destNCod)
        {
            valType = ValObjT;
            valLength = valL;
            destNameCode = destNCod;
        }
    }

    /// <summary>
    /// Classe statica che espone un dizionario che permette di ricavare, dall'ID
    /// di un oggetto del protocollo CTR, le relative proprietà dell'oggetto
    /// stesso, da utilizzare per la decodifica dei valori e la memorizzazione
    /// nella struttura StrategyResult
    /// </summary>
    public static class CTRObjsInfo
    {
        static Dictionary<ushort, CTRObjProps> objsInfo;

        /// <summary>
        /// Costruttore statico della classe (eseguito una sola volta alla prima
        /// invocazione di un metodo della classe stessa)
        /// </summary>
        static CTRObjsInfo()
        {
            objsInfo = new Dictionary<ushort, CTRObjProps>();

            // inizializza il dizionario con i dati di tutti gli oggetti di interesse

            // portata alle condizioni di misura
            objsInfo.Add((ushort)(CTRObj.Qm), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qm));        //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qm_15), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qm_15));  //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qm_1h), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qm_1h));  //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qmc), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qmc));      //v2 OK,

            // volume alle condizioni di misura
            objsInfo.Add((ushort)(CTRObj.Vm_g), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vm_g));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Vm_m), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vm_m));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Vm_1y), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vm_1y));  //v2 OK,

            // Portata alle condizioni termodinamiche di riferimento
            objsInfo.Add((ushort)(CTRObj.Qb), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qb));        //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qb_15), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qb_15));  //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qb_h), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qb_h));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Qbc), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Qbc));      //v2 OK,

            // Volume alle condizioni termodinamiche di riferimento
            objsInfo.Add((ushort)(CTRObj.Vb_g), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vb_g));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Vb_m), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vb_m));    //v2 OK,
            objsInfo.Add((ushort)(CTRObj.Vb_y), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vb_y));    //v2 OK,

            // Volume alle condizioni termodinamiche di riferimento in errore
            //objsInfo.Add((ushort)(CTRObj.Vbe_g), new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Vb_g));  //Per Alfa Centauri


            // Portata convenzionale alle condizioni termodinamiche di riferimento massima
            objsInfo.Add((ushort)(CTRObj.Qbc_max_15), new CTRObjProps(CTRObjType.SingleVal_HM, 3, OutType.Qbc_max_15));         //v2 3+1+1=5
            objsInfo.Add((ushort)(CTRObj.Qbc_max_h), new CTRObjProps(CTRObjType.SingleVal_HM, 3, OutType.Qbc_max_h));           //v2 3+1+1=5
            objsInfo.Add((ushort)(CTRObj.Qbc_max_g), new CTRObjProps(CTRObjType.SingleVal_HM, 3, OutType.Qbc_max_g));           //v2 3+1+1=5
            objsInfo.Add((ushort)(CTRObj.Qbc_max_m), new CTRObjProps(CTRObjType.SingleVal_DHM, 3, OutType.Qbc_max_m));          //v2 3+1+1+1=6
            objsInfo.Add((ushort)(CTRObj.Qbc_max_pf), new CTRObjProps(CTRObjType.SingleVal_mDHM, 3, OutType.Qbc_max_pf));       //v2 3+1+1+1+1=7
            objsInfo.Add((ushort)(CTRObj.Qbc_max_pfpre), new CTRObjProps(CTRObjType.SingleVal_mDHM, 3, OutType.Qbc_max_pfpre)); //v2 3+1+1+1+1=7



            //......................

            // Totalizzatore volumi alle condizioni di misura
            objsInfo.Add((ushort)(CTRObj.Tot_Vm), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vm));        //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vm_15), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vm_15));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vm_h), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vm_h));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vm_g), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vm_g));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vm_m), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vm_m));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vm_y), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vm_y));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vm_pf), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vm_pf));  //v2 OK

            objsInfo.Add((ushort)(CTRObj.Tot_Vme), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vme));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vme_g), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vme_g));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vme_pf), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vme_pf));  //v2 OK

            // Totalizzatore Volumi alle condizioni termodinamiche di riferimento
            objsInfo.Add((ushort)(CTRObj.Tot_Vb), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vb));        //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vb_15), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vb_15));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vb_h), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vb_h));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vb_g), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vb_g));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vb_m), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vb_m));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vb_y), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vb_y));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vb_pf), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vb_pf));  //v2 OK

            objsInfo.Add((ushort)(CTRObj.Tot_Vbe), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vbe));

            //Come outType uso Toto_Vme_g Se un giorno introdurrremo il Tot_Vbe_g devo sostituirlo
            objsInfo.Add((ushort)(CTRObj.Tot_Vbe_g), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vme_g));  //v2 OK  


            // Totalizzatore volumi alle condizioni termodinamiche di riferimento di fascia
            objsInfo.Add((ushort)(CTRObj.Tot_Vcor_f1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vcor_f1));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vcor_f2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vcor_f2));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vcor_f3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vcor_f3));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vpre_f1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vpre_f1));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vpre_f2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vpre_f2));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vpre_f3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vpre_f3));  //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Ve_f1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Ve_f1));      //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Ve_f2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Ve_f2));      //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Ve_f3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Ve_f3));      //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vep_f1), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vep_f1));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vep_f2), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vep_f2));    //v2 OK
            objsInfo.Add((ushort)(CTRObj.Tot_Vep_f3), new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Tot_Vep_f3));    //v2 OK

            //// volumi
            //objsInfo.Add(0x202, new CTRObjProps(SRDestination.Trace, 4, (int)TraceType.VolOraMis));

            //// 
            objsInfo.Add(0x400, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressMisIstant));                      //v2 OK

            //// pressioni
            objsInfo.Add((ushort)CTRObj.P_15, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.P_15));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.P_h, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.P_h));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.Pref_all, new CTRObjProps(CTRObjType.ValuesArray, 15, OutType.PressRifAll));           //v2 OK
            objsInfo.Add((ushort)CTRObj.Pb, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifVol));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.Ppcs, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifPCS));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.Pro, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifMassVol));               //v2 OK
            objsInfo.Add((ushort)CTRObj.Pris, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifRiserva));              //v2 OK
            objsInfo.Add((ushort)CTRObj.Ppre, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PressRifPreset));               //v2 OK

            //// temperature
            objsInfo.Add((ushort)CTRObj.T, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.T));                        //v2 OK
            objsInfo.Add((ushort)CTRObj.T_15, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.T_15));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.T_h, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.T_h));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.Tref_all, new CTRObjProps(CTRObjType.ValuesArray, 18, OutType.TempRifAll));           //v2 OK
            objsInfo.Add((ushort)CTRObj.Tb, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifVol));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.Tpcs, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifPCS));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.Tcb, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifCombPCS));               //v2 OK
            objsInfo.Add((ushort)CTRObj.Tro, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifMassVol));               //v2 OK
            objsInfo.Add((ushort)CTRObj.Tris, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifRiserva));              //v2 OK
            objsInfo.Add((ushort)CTRObj.Tpre, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TempRifPreset));               //v2 OK


            objsInfo.Add((ushort)CTRObj.Z_i, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Z_i));                    //v2 OK
            objsInfo.Add((ushort)CTRObj.RELDENSITY, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.RELDENSITY));          //v2 OK
            objsInfo.Add((ushort)CTRObj.AIRDENSITY, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.AIRDENSITY));          //v2 OK
            objsInfo.Add((ushort)CTRObj.GASDENSITY, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.GASDENSITY));              //v2 OK
            ////
            objsInfo.Add((ushort)CTRObj.H2C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.H2C));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.COC, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.COC));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.CH4C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.CH4C));                //v2 OK
            objsInfo.Add((ushort)CTRObj.N2C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.N2C));                  //v2 OK
            objsInfo.Add((ushort)CTRObj.CO2C, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.CO2C));                //v2 OK
            objsInfo.Add((ushort)CTRObj.Zb_i, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.Zb_i));                  //v2 OK
            //objsInfo.Add((ushort)CTRObj.PCS_i, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PCS_i));                //v2 OK
            objsInfo.Add((ushort)CTRObj.PCS_i_V2, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PCS));                //v2 OK
            objsInfo.Add((ushort)CTRObj.PCS_i_V8, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PCS));                //v2 OK

            objsInfo.Add((ushort)CTRObj.ALL_PA, new CTRObjProps(CTRObjType.MeterInfoType, 35, OutType.ALL_PA));         //v8 OK 12+5+4+6+3+4+1
            objsInfo.Add((ushort)CTRObj.NSA, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));             // da verificare
            objsInfo.Add((ushort)CTRObj.IdentifSW, new CTRObjProps(CTRObjType.MeterInfoType, 11, OutType.Parametri));   //v8 OK 4+4+3
            objsInfo.Add((ushort)CTRObj.VFM, new CTRObjProps(CTRObjType.SingleVal, 10, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.VFA, new CTRObjProps(CTRObjType.SingleVal, 10, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ClockLongFormat, new CTRObjProps(CTRObjType.MeterInfoType, 9, OutType.Clock));  //v8 OK 1+1+1+1+1+1+1+1+1
            objsInfo.Add((ushort)CTRObj.ShiftClock, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.ShiftClock));      //v8 OK
            objsInfo.Add((ushort)CTRObj.OFG, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.Parametri));                 //verifica v2
            objsInfo.Add((ushort)CTRObj.DayLightSaving, new CTRObjProps(CTRObjType.SingleVal_MDMD, 1, OutType.DayLightSaving)); //V2 1+1+1+1+1=5

            objsInfo.Add((ushort)CTRObj.Eventi, new CTRObjProps(CTRObjType.EventInfoType, 17, OutType.Eventi));         //v8 OK 1+1+1+1+1+2+1+1+5+4=18
            objsInfo.Add((ushort)CTRObj.EventiA, new CTRObjProps(CTRObjType.AlarmEventType, 17, OutType.EventiA));      //v8 OK 1+1+1+1+1+2+1+1+5+4=18
            objsInfo.Add((ushort)CTRObj.EventiT, new CTRObjProps(CTRObjType.TriggerEventType, 40, OutType.EventiT));    //v8 OK, 1+1+....
            objsInfo.Add((ushort)CTRObj.NEM, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ResetCodaEventi, new CTRObjProps(CTRObjType.Bin2x, 0, OutType.None));           //v8 2

            objsInfo.Add((ushort)CTRObj.Indirizzo, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.Indirizzo));        //v8 OK
            objsInfo.Add((ushort)CTRObj.InboundDataCommunicationParameters, new CTRObjProps(CTRObjType.Time_MdsWithoutQlf, 5, OutType.Parametri));  //v8 OK 1+2+1+1
            objsInfo.Add((ushort)CTRObj.InboundSMSCommunicationParameters, new CTRObjProps(CTRObjType.Time_MdsWithoutQlf, 5, OutType.Parametri));   //v8 NO
            objsInfo.Add((ushort)CTRObj.CallDataCenterForDataStrategy, new CTRObjProps(CTRObjType.ByteCoupleWithQlf, 2, OutType.Parametri));        //v8 NO
            objsInfo.Add((ushort)CTRObj.SendSmsToDataCenterStrategy, new CTRObjProps(CTRObjType.ByteCoupleWithQlf, 2, OutType.Parametri));          //v8 NO

            objsInfo.Add((ushort)CTRObj.RifTelServer1, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22
            objsInfo.Add((ushort)CTRObj.RifTelServer2, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22
            objsInfo.Add((ushort)CTRObj.RifTelServer3, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22
            objsInfo.Add((ushort)CTRObj.RifTelServer4, new CTRObjProps(CTRObjType.RifTelServerValue, 0, OutType.Parametri));    //v8 1+21=22

            objsInfo.Add((ushort)CTRObj.RifTelSAC1, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC2, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC3, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC4, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC5, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC6, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC7, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15
            objsInfo.Add((ushort)CTRObj.RifTelSAC8, new CTRObjProps(CTRObjType.RifTelSACValue, 0, OutType.Parametri));          //v8 1+14=15

            objsInfo.Add((ushort)CTRObj.FormuleCalcVol, new CTRObjProps(CTRObjType.SingleByte, 0, OutType.Parametri));          //v8 1
            objsInfo.Add((ushort)CTRObj.CfgSpontanee0, new CTRObjProps(CTRObjType.Voluntary, 0, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.CfgSpontanee1, new CTRObjProps(CTRObjType.Voluntary, 0, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.CfgSpontanee2, new CTRObjProps(CTRObjType.Voluntary, 0, OutType.Parametri));            //v8 4+4+4+4+4+4=24

            objsInfo.Add((ushort)CTRObj.BatterieAutonomiaResidua, new CTRObjProps(CTRObjType.Bin3Bin3, 3, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.BatterieOreUtilizzo, new CTRObjProps(CTRObjType.MeterInfoType, 3, OutType.Parametri));            //v8 4+4+4+4+4+4=24
            objsInfo.Add((ushort)CTRObj.SostituzioneBatterie, new CTRObjProps(CTRObjType.Bin1Bin1Bin1Bin1x, 4, OutType.Parametri));       //v8 1+1+1+1=4


            objsInfo.Add((ushort)CTRObj.WakeUp, new CTRObjProps(CTRObjType.WakeUpValue, 40, OutType.WakeUp));
            objsInfo.Add((ushort)CTRObj.TOSes_0, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.TOSes_0));

            objsInfo.Add((ushort)CTRObj.GSM1, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.GSM1));

            objsInfo.Add((ushort)CTRObj.GRPS_DCE1, new CTRObjProps(CTRObjType.GRPS_DCE, 111, OutType.Parametri));      //da controllare il mapping e la versione v
            objsInfo.Add((ushort)CTRObj.GRPS_DCE2, new CTRObjProps(CTRObjType.GRPS_DCE, 111, OutType.Parametri));      //da controllare il mapping e la versione v

            objsInfo.Add((ushort)CTRObj.PeriodoFatturaz, new CTRObjProps(CTRObjType.PeriodoFatturazValue, 4, OutType.PeriodoFatturaz));
            //objsInfo.Add((ushort)CTRObj.ProgTarif, new CTRObjProps(CTRObjType.ParameterValue, 0, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Pdr, new CTRObjProps(CTRObjType.Octet, 7, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password00, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password01, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password02, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password03, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password04, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password05, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password06, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password07, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password08, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password09, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password10, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password11, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password12, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password13, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password14, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password15, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password16, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password17, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password18, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password19, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password20, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password21, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password22, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password23, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password24, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password25, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password26, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password27, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password28, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password29, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password30, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password31, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password32, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password33, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password34, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password35, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password36, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password37, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password38, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password39, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password40, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password41, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password42, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password43, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password44, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password45, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password46, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password47, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password48, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Password49, new CTRObjProps(CTRObjType.PasswordValue, 6, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.Pin_DCE1, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Pin_DCE2, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Pin_DCE3, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Pin_DCE4, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.KeyC_0, new CTRObjProps(CTRObjType.KEY_MANAGEMENT, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC_1, new CTRObjProps(CTRObjType.KEY_MANAGEMENT, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC_2, new CTRObjProps(CTRObjType.KEY_MANAGEMENT, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC_3, new CTRObjProps(CTRObjType.KEY_MANAGEMENT, 32, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.KeyC_4, new CTRObjProps(CTRObjType.KEY_MANAGEMENT, 32, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.StatoSigilli, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.StatoSigilli));

            objsInfo.Add((ushort)CTRObj.VisualizzaStampaMessaggio, new CTRObjProps(CTRObjType.VisualizzaStampaMessaggioValue, 108, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.StatoDispositivo, new CTRObjProps(CTRObjType.SingleByte, 1, OutType.StatoDispositivo));
            objsInfo.Add((ushort)CTRObj.StatoValvola, new CTRObjProps(CTRObjType.SingleByte, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.DiagCorrente, new CTRObjProps(CTRObjType.SingleByte, 2, OutType.Diagnostica));
            objsInfo.Add((ushort)CTRObj.Diagnostica, new CTRObjProps(CTRObjType.SingleByte, 2, OutType.Diagnostica));

            //objsInfo.Add((ushort)CTRObj.DisattivaSigilli, new CTRObjProps(CTRObjType.SingleVal_NH, 2, OutType.Parametri)); // TODO da verificare
            objsInfo.Add((ushort)CTRObj.DisattivaSigilli, new CTRObjProps(CTRObjType.IdSigillo_ore, 2, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.AttivaSigilli, new CTRObjProps(CTRObjType.SingleHexVal, 1, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ModKeyC, new CTRObjProps(CTRObjType.KEY_MANAGEMENT, 32, OutType.Parametri));

            //objsInfo.Add(0x703, new CTRObjProps(SRDestination.Reading, 3, (int)ReadingType.TempMisMedia));
            // ...........


            //Oggetti per output digitali
            objsInfo.Add((ushort)CTRObj.Conf_DO_1, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Conf_DO_2, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Conf_DO_3, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Conf_DO_4, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Conf_DO_5, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Conf_DO_6, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Conf_DO_7, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Conf_DO_8, new CTRObjProps(CTRObjType.DOValue, 19, OutType.Parametri));

            //Oggetti per peso impulsi
            objsInfo.Add((ushort)CTRObj.Imp_Vm, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PesoImpulsi_Vm));
            objsInfo.Add((ushort)CTRObj.Imp_Vbs, new CTRObjProps(CTRObjType.SingleVal, 3, OutType.PesoImpulsi_Vbs));

            objsInfo.Add((ushort)CTRObj.ValveCommand, new CTRObjProps(CTRObjType.ValveCommand, 0, OutType.Parametri));          //1+16
            objsInfo.Add((ushort)CTRObj.Custom81A0Object, new CTRObjProps(CTRObjType.SingleByte, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.Custom9700Object, new CTRObjProps(CTRObjType.SingleVal, 2, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CustomA001Object, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CustomA006Object, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CustomA007Object, new CTRObjProps(CTRObjType.SingleVal, 4, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.CAP, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.EMSize, new CTRObjProps(CTRObjType.SingleVal, 1, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.CCCode, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.ModemStatus, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.StatoComunicazione, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));

            objsInfo.Add((ushort)CTRObj.An_CONT, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.An_CORR, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
            objsInfo.Add((ushort)CTRObj.PGV, new CTRObjProps(CTRObjType.SingleVal, 16, OutType.Parametri));
        }

        /// <summary>
        /// Ritorna le proprieta' dell'oggetto con il codice specificato, o null se
        /// l'oggetto non è presente nel dizionario
        /// </summary>
        /// <param name="wObjId">codice identificativo dell'oggetto</param>
        /// <returns>proprieta' dell'oggetto o null</returns>
        public static CTRObjProps GetObjProps(ushort wObjId)
        {
            if (objsInfo.ContainsKey(wObjId))
            {
                return objsInfo[wObjId];
            }
            return null;
        }
        /// <summary>
        /// Ritorna le proprieta' dell'oggetto con il codice specificato, o null se
        /// l'oggetto non è presente nel dizionario
        /// </summary>
        /// <param name="wObjId">codice identificativo dell'oggetto</param>
        /// <returns>proprieta' dell'oggetto o null</returns>
        public static CTRObjProps GetObjProps(CTRObj wObjId)
        {
            return GetObjProps((ushort)wObjId);
        }
    }

    public class CTRObjVal
    {
        public CTRObj ObjId { get; private set; }
        public ushort ObjVal { get; private set; }

        public CTRObjVal(CTRObj objId, ushort objVal)
        {
            ObjId = objId;
            ObjVal = objVal;
        }

        public static CTRObj ParseObjectId(string classicIdFormat)
        {
            string id = classicIdFormat.Replace(".", string.Empty);
            return (CTRObj)ushort.Parse(id, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        public static bool TryParseObjectId(string classicIdFormat, out CTRObj ctrObject)
        {
            ctrObject = (CTRObj)0;
            string id = classicIdFormat.Replace(".", string.Empty);
            ushort uObj;
            bool found = false;
            bool parsed = UInt16.TryParse(id, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uObj);
            //if (parsed)
            //{
            //    foreach (ushort value in Enum.GetValues(typeof(CTRObj)))
            //    {
            //        if (value == uObj)
            //        {
            //            ctrObject = (CTRObj)uObj;
            //            found = true;
            //            break;
            //        }
            //    }
            //}

            if (parsed)
            {
                if (!string.IsNullOrEmpty(Enum.GetName(typeof(CTRObj), uObj)))
                {
                    ctrObject = (CTRObj)uObj;
                    found = true;
                }
            }

            return parsed & found;
        }

        public static byte[] ConvertObjectIdToBytes(CTRObj id)
        {
            ulong borrow = (ulong)id;
            byte[] bytes = new byte[2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[bytes.Length - i - 1] = (byte)(borrow & 0xFF);
                borrow = borrow >> 8;
            }
            return bytes;
        }

        /// <summary>
        /// Ritorna una stringa in formato AA.B.C dell'oggetto passato come parametro. Modificata per essere invertibile con CTRObjVal.ParseObjectId
        /// </summary>
        /// <param name="id">Oggetto CTR</param>
        /// <returns>Stringa di valori esadecimali separati da punti</returns>
        public static string ConvertObjectIdToString(CTRObj id)
        {
            ushort idValue = (ushort)id;
            //Modificata per produrre risultati del tipo AA.B.C anziché AA.0B.0C
            //return string.Format(CultureInfo.InvariantCulture, "{0:x2}.{1:x2}.{2:x2}", 
            return string.Format(CultureInfo.InvariantCulture, "{0:x}.{1:x1}.{2:x1}",
                ((idValue >> 8) & 0xFF),
                ((idValue >> 4) & 0xF),
                (idValue & 0xF)).ToUpper();
        }

        public static byte[] FormatSingleValue(int numberOfBytes, double d)
        {
            byte kMolt = 0;

            if (d < 0)
                throw new ArgumentException("Parameter value must be non-negative.", "d");

            //int numberOfBytes = props.valLength;
            ulong maxValue = (ulong)(1 << (8 * numberOfBytes));
            decimal decimals = (decimal)(d - WMHelper.Truncate(d));

            while (decimals != 0 && kMolt < 7 && d < maxValue)
            {
                d *= 10;
                kMolt++;
                decimals = (decimal)(d - WMHelper.Truncate(d));
            }

            if (d >= maxValue)
            {
                if (kMolt == 0)
                    throw new ArgumentException("Parameter value is too large.", "d");

                d /= 10;
                kMolt--;
            }

            ulong final = (ulong)WMHelper.Truncate(d);
            byte[] bytes = new byte[1 + numberOfBytes];
            bytes[0] = kMolt;
            for (int i = 1; i <= numberOfBytes; i++)
            {
                bytes[bytes.Length - i] = (byte)(final & 0xFF);
                final = final >> 8;
            }

            return bytes;
        }
    }
}
