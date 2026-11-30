using System.Collections.Generic;

namespace RETIAMM.Comm.Ctr.Types
{
    public enum ServRefType
    {
        Nessuno = 0,
        PSTN = 1,
        GSM_SMS = 2,
        SMS_GSM_GPRS = 3,
        ADSL = 4,
        ISDN = 5,
        Ethernet = 6,
        RouterWireless = 7,
        RouterPLC = 8,
        Dedicata = 9,
        GPRS_TCPIP = 10,
        GSM_Dati = 11,
        SMS = 12,
        GPRS_TCPIPV6 = 13,
        SMS_GSM_GPRSIPV6 = 14,
        Riservato = 15
    }

    public class ServerReferenceGroupEntry
    {
        public ServRefType Tipo { get; set; }
        public string IP { get; set; }
        public string Porta { get; set; }
        public string NumTel { get; set; }
    }

    public class ServerReferenceGroup
    {
        public List<ServerReferenceGroupEntry> Entries = new List<ServerReferenceGroupEntry>();
    }
}
