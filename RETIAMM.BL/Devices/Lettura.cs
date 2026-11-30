using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;
using SimpleOrm;

namespace RETIAMM.BL.Devices
{
    public class Lettura
    {
        [Column("IDN")]
        public string IDAzienda { get; set; }
        [Column("KUT")]
        public string KUT { get; set; }
        [Column("DTCL")]
        public string DataLettura { get; set; }
        public DateTime DataLetturaDT
        {
            get { return SimpleOrmExtensions .UnpackDateTime(DataLettura).Value; }
            set { DataLettura = SimpleOrmExtensions.PackDateTime(value); }
        }
        [Column("DTE")]
        public string DataEffettuazione { get; set; }
        public DateTime DataEffettuazioneDT
        {
            get { return SimpleOrmExtensions.UnpackDateTime(DataEffettuazione).Value; }
            set { DataEffettuazione = SimpleOrmExtensions.PackDateTime(value); }
        }
        [Column("IDL")]
        public string IdLinea { get; set; }
        [Column("KUTF")]
        public string KUTF { get; set; }
        [Column("TLE")]
        public DBEnums.TipoLettura TipoLettura { get; set; }
        [Column("FST")]
        public DBEnums.ValiditaDato StatoLettura { get; set; }
        [Column("LEG")]
        public DBEnums.StatoOraLegale OraLegale { get; set; }
        [Column("TYPL")]
        public DBEnums.GrandezzaLettura Tipologia { get; set; }
        [Column("NFA")]
        public int NumFasce { get; set; }
        public double Fascia1 { get; set; }
        public double Fascia2 { get; set; }
        public double Fascia3 { get; set; }

        //aggiunta per sistemi di protezione catodica

        public double Fascia4 { get; set; }
    }
}
