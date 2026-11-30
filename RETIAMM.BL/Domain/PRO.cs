using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;

namespace RetiAMMNet.BL
{
    public class PRO
    {
        [Column("IDN")]
        public string IDN { get; set; }

        [Column("KPR")]
        public string KPR { get; set; }

        [Column("CODPRO")]
        public string CODPRO { get; set; }

        [Column("DPR")]
        public string DPR { get; set; }

        [Column("TYP")]
        public string TYP { get; set; }

        [Column("FVW")]
        public string FVW { get; set; }

        [Column("FCP")]
        public string FCP { get; set; }

        [Column("FUP")]
        public string FUP { get; set; }

        [Column("FRT")]
        public string FRT { get; set; }

        [Column("FRP")]
        public string FRP { get; set; }

        [Column("FSM")]
        public string FSM { get; set; }

        [Column("FSG")]
        public string FSG { get; set; }
    }
}
