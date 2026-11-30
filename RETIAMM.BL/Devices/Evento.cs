using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using DBEnum;

namespace RETIAMM.BL.Devices
{
    public class Evento
    {
        [Column("IDN")]
        public string IDAzienda { get; set; }
        [Column("DTE")]
        public string DataEvento { get; set; }
        public DateTime? DataEventoDT
        {
            get { return SimpleOrmExtensions.UnpackDateTimeSec(DataEvento); }
            set { DataEvento = SimpleOrmExtensions.PackDateTimeSec(value.Value); }
        }
        [Column("DTLE")]
        private string DataLetturaEvento { get; set; }
        public DateTime? DataLetturaEventoDT
        {
            get { return SimpleOrmExtensions.UnpackDateTime(DataLetturaEvento); }
            set { DataLetturaEvento = SimpleOrmExtensions.PackDateTime(value); }
        }
        [Column("MSG")]
        public string Messaggio { get; set; }
        [Column("KUT")]
        public string KUT { get; set; }
        [Column("CODEVE")]
        public string Codice { get; set; }
        [Column("HXC")]
        public string Esadecimale { get; set; }
        [Column("IA1")]
        public string InfoAggiuntive1 { get; set; }
        [Column("IA2")]
        public string InfoAggiuntive2 { get; set; }
        [Column("FIF")]
        public TipoDataEvento FlagDataEvento { get; set; }
        [Column("SRCQ")]
        public int SourceQueue { get; set; }
        [Column("IDL")]
        public string IdLinea { get; set; }
        [Load(true)]
        public string KUTF { get; set; }

        public enum TipoDataEvento
        {
            [DBValue("F")]
            FineEvento,
            [DBValue("I")]
            InizioEvento,
            [DBValue("N")]
            DataSecca
        }
    }
}
