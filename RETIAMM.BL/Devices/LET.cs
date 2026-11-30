using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using DBEnum;

namespace RETIAMM.BL.Devices
{
    public class LET
    {
        public enum FSTValues
        {
            [DBValue("0")]
            Ok,
            [DBValue("1")]
            Invalide,
            [DBValue("2")]
            OutOfRange
        }

        public enum LEGValues
        {
            [DBValue("S")]
            Solare,
            [DBValue("L")]
            Legale,
        }

        public enum TLEValues
        {
            [DBValue("C")]
            ChiusuraMese,
            [DBValue("A")]
            Iniziale,
            [DBValue("Z")]
            Finale,
            [DBValue("I")]
            Istantanea,
        }

        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string KOP { get; set; }

        [Load(true)]
        public int KID { get; set; }

        [Load(true)]
        public string CODUTE { get; set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime DTE { get; set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime DTCL { get; set; }

        [Load(true)]
        public FSTValues FST { get; set; }

        [Load(true)]
        public LEGValues LEG { get; set; }

        [Load(true)]
        public TLEValues TLE { get; set; }

        [Load(true)]
        public int NFA { get; set; }

        [Load(true)]
        public string TYPL { get; set; }

        [Load(true)]
        public float D1F1 { get; set; }

        [Load(true)]
        public float D1F2 { get; set; }

        [Load(true)]
        public float D1F3 { get; set; }

        [Load(true)]
        public int SENT { get; set; }

        [Load(true)]
        [StringDate(14)]
        public DateTime? SENTDATE { get; set; }

        [Load(true)]
        public int IDL { get; set; }

        [Load(true)]
        public string KLREAD { get; set; }
    }
}
