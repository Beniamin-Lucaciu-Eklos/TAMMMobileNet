using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Types
{
    public enum TipoTable
    {
        TableDE0,
        TableDEC,
        TableDECF,
        TableDECF1,
        TableDECF2,
        TableDatiFatt,
        TableDatiFattMassMarket,
        TableDatiFattElettrico
    }

    public enum CommandName
    {
        SetValue,
        ExecuteFunction,
        Download,
        PreDownload,
        PostDownload,
        Raw
    }

    public enum Costruttore
    {
        ITRON_CORUS,
        ITRON_SMARTCOMPACT,
        ITRON_ECORA,
        ITRON_GALLUS,
        CPL_ECOR,
        CPL_EG,
        TECNOSYSTEM_PITAGORA,
        ELGAS_PICOELCOR,
        ELSTER_MTU155,
        ELSTER_THEMIS,
        ELSTER_EK280,
        METRIX_MX3000,
        DeD_IMPFC,
        FIMIGAS_UNIGAS300,
        FIORENTINI_EXPLORER,
        FIORENTINI_HM,
        TECNOSYSTEM_ECOCUBO,
        FIORENTINI_FIO,
        FIORENTINI_FIO2,
        FAST,
        IGS,
        AIMAG,
        METERSIT,
        METERSIT_169,
        LANDISGYR,
        SENECA,
        SACOFGAS,
        SIEMENS,
        ELCON,
        WEBDYN,
        WEBDYN_GW,
        ISKRA,
        GASNATURAL,
        FLONIDAN_UNIFLO,
        CABINA_FIO,
        SAMGAS_RSE_GSM,
        SAMGAS_RSE_169,
        PAFAL,
        METERITALIA_F4,
        FIORENTINI_DL,
        ALFACENTAURI,
        TERRANOVA_GW,
        TERRANOVA_NMS,          //Non visibile a MDM
        YULONGDA,
        XEXUN,
        FIORENTINI_MINIDL,
        EDMI_PP4,
        TELEREADING_GW,
        DIGICOM_GW,
        OLIVETTI_GW,
        EDMI_GW,
        URMET_GW,
        AEM_GSM,
        AEM_169,
        DRESSER_GSM,
        FIORENTINI_FLOWEB,
        METERITALIA_F4_169,
        EDMI_169,
        FIORENTINI_SMARTLOGDL,
        TECNOSYSTEM_NEXT,
    }

    public enum MeterDiag
    {
        Low_battery,
        Registro_eventi_90,
        Allarme_generico,
        No_connessione_convertitore,
        Registro_eventi_pieno,
        Disallineamento_clock,
        Allarme_hardware,
        Temperatura_fuori_range,
        Pressione_fuori_range,      //Downstream
        Pressione_upstream_fuori_range,
        Portata_contatore_fuori_limite,
        Errore_valvola_in_chiusura,
        Errore_valvola_in_apertura,
        Errore_valvola_bloccata,
        Stato_non_previsto,
        Allarme_non_gestito,
        Errore_attuazione,
        Flusso_inverso,
        Perdita_rilevata,
        Errore_comunicazione,
        Guasto_alimentazione,
    }

    public enum NTForcingType
    {
        Dismiss,
        Enroll,
        LaidOff,
        Orphan,
    }

    public enum StatoComando
    {
        Ko,
        Ok,
        Pendente,
        Annullato,
        Timeout,
        InEsecuzione,
        Waiting         //Un terzo attore lo ha preso in carico (NM per SAC, CONC per NM)
    }

    public enum FSAType
    {
        Enrolled,
        Visible,
        BlackListed
    }

    public enum CommunicationResult
    {
        OK,
        OK_WarningPDR,
        OK_NoData,
        WrongPDR,
        WrongStrategy,
        WrongTelNum,
        InvalidPacket,
        WrongCPA,
        MissingKeys,
        TimeoutExpired,
        TemporaryFailure,
        WrongPassword
    }

    public enum CTRCommunicationMode
    {
        Primary,
        Backup,
        DataRequest,
        Asynchronous,
        RealTime,
        Alarm,
    }
}