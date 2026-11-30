using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public enum DLMSPP3Status : byte
    {
        NotRegistered = 0,
        RegisteredHomeNetwork = 1,
        SearchingNewOperator = 2,
        RegistrationDenied = 3,
        Unknown = 4,
        RegisteredRoaming = 5
    }

    public enum DLMSPP3CustomStatus : byte
    {
        Undefined = 0x0,
        ErrorOfAccessCommunicationModule = 0x1,
        ErrorCommunicationModuleConfiguration = 0x2,
        InsufficientField = 0x3,
        CallSuccessful = 0x4,
        NoNetworkConnection = 0x5,
        NoConnectionWithClient = 0x6,
        CallUnsuccessful = 0x7,
        ConfigurationError = 0x8,
        SIMNotPresent = 0x9,
        WrongSIMPIN = 0xA,
        WrongCCID = 0xB,
        CallInProgress = 0xC,
        NoModemRegistrationResponse = 0xFE,
    }

    public enum DLMSPP3SamgasNBIoTCustomStatus : byte
    {
        Undefined = 0x0,
        FrameTransmissionStarted = 0x40,
        TransmissionSessionCompletedAndPSMActive = 0xD0,
        TransmissionSessionCompletedAndPSMInactive = 0xD1,

        //64(0x40) = “Tentativo di invio trama eseguito” / “Frame transmission started ” : questo valore di stato è da considerarsi temporaneo, legato al timeout massimo di sessione (session_max_duration) che viene impostato di default nei contatori a 120’’, se scade il timeout e questo stato rimane finale, non vi è sicurezza che la trama abbia raggiunto la rete; nel caso in cui la modalità PSM fosse disabilitata nel contatore, e solo in questo caso, il valore “64” può anche essere indice di chiamata completata con successo ma sempre al termine del periodo max di sessione (non esiste altro modo per capire che il modem ha terminato la comunicazione);
        //208(0xD0) = “Sessione di trasmissione completata e PSM attivo” / “Transmission session completed and PSM active” : questo è un esito di successo completo;
        //209(0xD0) = “Trasmissione completata ma PSM non attivo” / “Transmission session completed but PSM inactive”: questo è un esito di successo parziale in quanto la trama è stata consegnata alla rete, ma il modem non ha ricevuto conferma che il proprio indirizzo IP resti registrato come richiesto dalla modalità PSM della tecnologia NB-IoT.
    }

    public enum DLMSSamgasGSMDiasticCustomStatus : byte
    {
        ModemStartUp = 0x0,
        ErrorOfAccessCommunicationModule = 0x20,
        FrameTransmissionStarted = 0x40,
        ErrorCommunicationModuleConfiguration = 0x50,
        WrongSIMPIN = 0xA0,
        NBIoTNetworkAttached = 0xC0,
        TransmissionSessionCompletedAndPSMActive = 0xD0,
        TransmissionSessionCompletedAndPSMInactive = 0xD1,
        CommunicationAttemptDenied = 0xD2,
        TransmissionSessionCompletedAndPDPContextLoss = 0xD3,
    }
}
