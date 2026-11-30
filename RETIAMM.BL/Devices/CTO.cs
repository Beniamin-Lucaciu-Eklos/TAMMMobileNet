using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;

namespace RETIAMM.BL.Devices
{
    public class CTO
    {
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
        public DateTime? DTL { get; set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? DTC { get; set; }

        [Load(true)]
        public string CODMIS { get; set; }

        [Load(true)]
        public string TYPC { get; set; }

        [Load(true)]
        public long IDL { get; set; }

        [Load(true)]
        public int Sent { get; set; }

        [Load(true)]
        [StringDate(14)]
        public DateTime? SENTDATE { get; set; }

        [Load(true)]
        public double? VTOT { get; set; }

        [Load(true)]
        public double? H01 { get; set; }

        [Load(true)]
        public double? H02 { get; set; }

        [Load(true)]
        public double? H03 { get; set; }

        [Load(true)]
        public double? H04 { get; set; }

        [Load(true)]
        public double? H05 { get; set; }

        [Load(true)]
        public double? H06 { get; set; }

        [Load(true)]
        public double? H07 { get; set; }

        [Load(true)]
        public double? H08 { get; set; }

        [Load(true)]
        public double? H09 { get; set; }

        [Load(true)]
        public double? H10 { get; set; }

        [Load(true)]
        public double? H11 { get; set; }

        [Load(true)]
        public double? H12 { get; set; }

        [Load(true)]
        public double? H13 { get; set; }

        [Load(true)]
        public double? H14 { get; set; }

        [Load(true)]
        public double? H15 { get; set; }

        [Load(true)]
        public double? H16 { get; set; }

        [Load(true)]
        public double? H17 { get; set; }

        [Load(true)]
        public double? H18 { get; set; }

        [Load(true)]
        public double? H19 { get; set; }

        [Load(true)]
        public double? H20 { get; set; }

        [Load(true)]
        public double? H21 { get; set; }

        [Load(true)]
        public double? H22 { get; set; }

        [Load(true)]
        public double? H23 { get; set; }

        [Load(true)]
        public double? H24 { get; set; }

        [Load(true)]
        public double? H25 { get; set; }

        [Load(true)]
        public string CTOT { get; set; }

        [Load(true)]
        public string FSO { get; set; }

        [Load(true)]
        public string LTOT { get; set; }

        [Load(true)]
        public string L01 { get; set; }

        [Load(true)]
        public string L02 { get; set; }

        [Load(true)]
        public string L03 { get; set; }

        [Load(true)]
        public string L04 { get; set; }

        [Load(true)]
        public string L05 { get; set; }

        [Load(true)]
        public string L06 { get; set; }

        [Load(true)]
        public string L07 { get; set; }

        [Load(true)]
        public string L08 { get; set; }

        [Load(true)]
        public string L09 { get; set; }

        [Load(true)]
        public string L10 { get; set; }

        [Load(true)]
        public string L11 { get; set; }

        [Load(true)]
        public string L12 { get; set; }

        [Load(true)]
        public string L13 { get; set; }

        [Load(true)]
        public string L14 { get; set; }

        [Load(true)]
        public string L15 { get; set; }

        [Load(true)]
        public string L16 { get; set; }

        [Load(true)]
        public string L17 { get; set; }

        [Load(true)]
        public string L18 { get; set; }

        [Load(true)]
        public string L19 { get; set; }

        [Load(true)]
        public string L20 { get; set; }

        [Load(true)]
        public string L21 { get; set; }

        [Load(true)]
        public string L22 { get; set; }

        [Load(true)]
        public string L23 { get; set; }

        [Load(true)]
        public string L24 { get; set; }

        [Load(true)]
        public string L25 { get; set; }

        [Load(true)]
        public string C01 { get; set; }

        [Load(true)]
        public string C02 { get; set; }

        [Load(true)]
        public string C03 { get; set; }

        [Load(true)]
        public string C04 { get; set; }

        [Load(true)]
        public string C05 { get; set; }

        [Load(true)]
        public string C06 { get; set; }

        [Load(true)]
        public string C07 { get; set; }

        [Load(true)]
        public string C08 { get; set; }

        [Load(true)]
        public string C09 { get; set; }

        [Load(true)]
        public string C10 { get; set; }

        [Load(true)]
        public string C11 { get; set; }

        [Load(true)]
        public string C12 { get; set; }

        [Load(true)]
        public string C13 { get; set; }

        [Load(true)]
        public string C14 { get; set; }

        [Load(true)]
        public string LC5 { get; set; }

        [Load(true)]
        public string C16 { get; set; }

        [Load(true)]
        public string C17 { get; set; }

        [Load(true)]
        public string C18 { get; set; }

        [Load(true)]
        public string C19 { get; set; }

        [Load(true)]
        public string C20 { get; set; }

        [Load(true)]
        public string C21 { get; set; }

        [Load(true)]
        public string C22 { get; set; }

        [Load(true)]
        public string C23 { get; set; }

        [Load(true)]
        public string C24 { get; set; }

        [Load(true)]
        public string C25 { get; set; }

        [Load(true)]
        public string KLREAD { get; set; }
    }
}
