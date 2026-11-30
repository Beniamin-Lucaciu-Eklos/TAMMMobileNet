using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using DBEnum;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Attributes;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.IValue;

namespace RETIAMM.BL.Domain
{
    public class OPE
    {
        public OPE()
        {
            Usn = new ValueInfo<string>(null, "Usn");
        }

        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string KOP { get; set; }

        [Load(true)]
        protected string USN
        {
            get { return Usn.Value; }
            set { Usn.SetValue(value); }
        }

        [MaxLength(25)]
        public IValueInfo<string> Usn { get; private set; }

        [Load(true)]
        public string PSW { get; set; }

        [Load(true)]
        public string CODOP { get; set; }

        [Load(true)]
        public string COG { get; set; }

        [Load(true)]
        public string NOM { get; set; }

        [Load(true)]
        public string EML { get; set; }

        [Load(true)]
        public Status FST { get; set; }

        [Load(true)]
        public OPE_BASE_AMM.NeutralCulture LNG { get; set; }

        [Load(true)]
        [StringDate(8)]
        public DateTime? DTPSW { get; set; }

        public static implicit operator OPE_AMM(OPE ope)
        {
            OPE_AMM opeAmm = new OPE_AMM();
            opeAmm.IDN = ope.IDN;
            opeAmm.KOP = ope.KOP;
            opeAmm.USN = ope.USN;
            opeAmm.PSW = ope.PSW;
            opeAmm.CODOP = ope.CODOP;
            opeAmm.COG = ope.COG;
            opeAmm.NOM = ope.NOM;
            opeAmm.EML = ope.EML;
            opeAmm.FST = DBEnum<OPE_BASE_AMM.Status>.Parse(ope.FST.ToString());
            opeAmm.LNG = DBEnum<OPE_BASE_AMM.NeutralCulture>.Parse(ope.LNG.ToString());

            return opeAmm;
        }

        public static implicit operator OPE(OPE_AMM opeAmm)
        {
            OPE ope = new OPE();
            ope.IDN = opeAmm.IDN;
            ope.KOP = opeAmm.KOP;
            ope.USN = opeAmm.USN;
            ope.PSW = opeAmm.PSW;
            ope.CODOP = opeAmm.CODOP;
            ope.COG = opeAmm.COG;
            ope.NOM = opeAmm.NOM;
            ope.EML = opeAmm.EML;
            ope.FST = DBEnum<Status>.Parse(opeAmm.FST.ToString());
            ope.LNG = DBEnum<OPE_BASE_AMM.NeutralCulture>.Parse(opeAmm.LNG.ToString());

            return ope;
        }

        public enum Status
        {
            [DBValue("Y")]
            [DBDescription("Attivo")]
            Active,
            [DBValue("N")]
            [DBDescription("Disabilitato")]
            Disabled,
            [DBValue("X")]
            [DBDescription("Primo Accesso")]
            FirstAccess,
        }
    }
}
