using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using DBEnum;

namespace RETIAMM.BL.Devices
{
    public class CurvaOraria
    {
        [Column("IDN")]
        public string IDAzienda { get; set; }
        [Column("KUT")]
        public string KUT { get; set; }
        [Column("DTL")]
        public string DataLettura { get; set; }
        public DateTime DataLetturaDT
        {
            get { return SimpleOrmExtensions.UnpackDateTime(DataLettura).Value; }
            set { DataLettura = SimpleOrmExtensions.PackDateTime(value); }
        }
        [Column("DTC")]
        public string DataCampionamento { get; set; }
        public DateTime DataCampionamentoDT
        {
            get { return SimpleOrmExtensions.UnpackDateTime(DataCampionamento).Value; }
            set { DataCampionamento = SimpleOrmExtensions.PackDateTime(value); }
        }
        [Column("IDL")]
        public string IdLinea { get; set; }
        [Column("KUTF")]
        public string KUTF { get; set; }
        [Column("TYPC")]
        public DBEnums.GrandezzaTrace Typ { get; set; }
        public double[] Curva { get; set; }
        public DBEnums.ValiditaDato[] Controlli { get; set; }
        public DBEnums.StatoOraLegale[] OraLegale { get; set; }
    }

}
