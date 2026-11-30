using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using DBEnum;

namespace RETIAMM.BL.Devices
{
    public class EVE
    {
        public enum LEGValues
        {
            [DBValue("S")]
            Solare,
            [DBValue("L")]
            Legale,
        }

        public enum FIFValues
        {
            [DBValue("I")]
            InizioEvento,
            [DBValue("F")]
            FineEvento,
            [DBValue("N")]
            DataSecceEvento,
        }

        public enum FSOValues
        {
            [DBValue("S")]
            Shift,
            [DBValue("N")]
            NoShift
        }

        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string KOP { get; set; }

        [Load(true)]
        public int KID { get; set; }

        [Load(true)]
        public string CODEVE { get; set; }

        [Load(true)]
        public string CODUTE { get; set; }

        [Load(true)]
        public string MSG { get; set; }

        [Load(true)]
        public string HXC { get; set; }

        [Load(true)]
        public string IA1 { get; set; }

        [Load(true)]
        public string IA2 { get; set; }

        [Load(true)]
        [StringDate(14)]
        public DateTime DTE { get; set; }

        [Load(true)]
        [StringDate(14)]
        public DateTime? DTLE { get; set; }

        [Load(true)]
        public FIFValues FIF { get; set; }

        [Load(true)]
        public LEGValues LEG { get; set; }

        [Load(true)]
        public FSOValues FSO { get; set; }

        [Load(true)]
        public int IDL { get; set; }

        [Load(true)]
        public int SENT { get; set; }

        [Load(true)]
        public string SENTDATE { set; get; }

        [Load(true)]
        public int SRCQ { get; set; }

        [Load(true)]
        public string KLREAD { get; set; }
    }
}
