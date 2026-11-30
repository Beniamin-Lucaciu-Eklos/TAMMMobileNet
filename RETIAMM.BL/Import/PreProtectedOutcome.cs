using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace RETIAMM.BL.Import
{
    [XmlRoot("retiamm", Namespace = "http://retiamm.terranovasoftware.eu/PreProtectedOutcome")]
    public class PreProtectedOutcome
    {
        public PreProtectedOutcome()
        {
        }

        [XmlAttribute("serialNumber")]
        public string SerialNumber { get; set; }

        [XmlElement("comando")]
        public Comando Comando { get; set; }

        [XmlElement("finestra")]
        public FinestraManutenzione Finestra { get; set; }
    }

    public class Comando
    {
        public Comando()
        {
        }

        [XmlAttribute("id")]
        public string ID { get; set; }
        public string Value { get; set; }
    }

    public class FinestraManutenzione
    {
        [XmlAttribute("keymt")]
        public string KeyMT { get; set; }

        [XmlAttribute("ui-password")]
        public string UIPassword { get; set; }

        [XmlAttribute("inizio-validita")]
        public DateTime? StartDate { get; set; }

        [XmlAttribute("durata-validita")]
        public string DurationValidated { get; set; }

        [XmlAttribute("diritti")]
        public string Diritti { get; set; }
    }
}
