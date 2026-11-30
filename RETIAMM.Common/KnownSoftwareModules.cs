using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common
{
    public class KnownSoftwareModules : IEnumerable<string>
    {
        private static readonly KnownSoftwareModules _instance = new KnownSoftwareModules();

        private List<string> _modules;

        static KnownSoftwareModules() { }

        private KnownSoftwareModules()
        {
            _modules = new List<string>()
            {
                AET, WFM, DIP, DIM, DGM, DGC, DGT, DGW, FIP, FIM, C40, C10,
                D10, D40, FDL, MS1, F10, F40, TNV, FIB, FDK, HPP, DIB, DIS,
                MDO, EBM, EBT, TPT
            };
        }

        public static KnownSoftwareModules Instance { get { return _instance; } }

        public const string AET = "AET";// Scadenza Try&Buy, se 99999999 allora non scade, se null è scaduta
        public const string WFM = "WFM";// Integrazione con RETIWFA o altro applicativo di Work Force Automation
        public const string DIP = "DIP";// RETIAMM MOBILE - RMB - Gestione GDM ≤g6 Punto-punto
        public const string DIM = "DIM";// RETIAMM MOBILE - RMB - Gestione GDM ≤g6 Multi-punto UNITS 11291
        public const string DGM = "DGM";// Tutti i concentratori
        public const string DGC = "DGC";// Concentratori DIGICOM
        public const string DGT = "DGT";// Concentratori TIESSE
        public const string DGW = "DGW";// Concentratori MENOWATT
        public const string FIP = "FIP";// Fiorentini interoperabili DLMS Punto-punto
        public const string FIM = "FIM";// Fiorentini interoperabili DLMS Punto-multipunto
        public const string C40 = "C40";// RETIAMM MOBILE - RMB - Gestione GDM protocollo CTR >g40
        public const string C10 = "C10";// RETIAMM MOBILE - RMB - Gestione GDM protocollo CTR >g6 e ≤g40
        public const string D10 = "D10";// RETIAMM MOBILE - RMB - Gestione GDM protocollo DLMS >g6 e ≤g40'
        public const string D40 = "D40";// RETIAMM MOBILE - RMB - Gestione GDM protocollo DLMS >g40'
        public const string FDL = "FDL";// MINI_DL Fiorentini
        public const string MS1 = "MS1"; //R-XMS1 RETIAMM - SAC Modulo Base - Gestione DB Anagrafiche, Strategie, Connessioni Modem
        public const string F10 = "F10"; //R-GMBSC - RETIAMM MOBILE - RMB - Gestione GDM >g6 e ≤g40  PIETRO FIORENTINI
        public const string F40 = "F40"; //R-GMBSI - RETIAMM MOBILE - RMB - Gestione GDM >g40 PIETRO FIORENTINI
        public const string TNV = "TNV"; //Abilita i dispositivi demo Terranova
        public const string FIB = "FIB"; // RETIAMM MOBILE - RMB - Gestione SAMGAS NBIoT
        public const string FDK = "FDK";// Drone Kompact
        public const string HPP = "HPP";// HPMeter GSM
        public const string DIB = "DIB";// RETIAMM MOBILE - RMB - Gestione GDM ≤g6 NB-IoT
        public const string DIS = "DIS";// Dati a isola
        public const string MDO = "MDO";// Mobile Diagnostics Output
        public const string EBM = "EBM";// RETIAMM MOBILE - RMB - Gestione Misuratori EE BT monofase con protocollo DLMS NB-IoT
        public const string EBT = "EBT";// RETIAMM MOBILE - RMB - Gestione Misuratori EE BT trifase con protocollo DLMS NB-IoT 
        public const string TPT = "TPT"; // R-GMBTP    RETIAMM MOBILE - RMB - Gestione Tecnosystem Pitagora 

        public bool Contains(string item)
        {
            return _modules.Contains(item);
        }

        public IEnumerator<string> GetEnumerator()
        {
            return _modules.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}