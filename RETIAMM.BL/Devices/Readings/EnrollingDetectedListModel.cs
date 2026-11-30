using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices.Readings;
using System.Threading;
using System.Windows.Media;
using DBEnum;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Common.Extensions;
using System.Xml;
using System.Xml.Serialization;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.BL.Devices.Readings
{
    [Serializable, XmlRoot("enrollingDetectedListModels")]
    public class EnrollingDetectedListModelXmlArray : DataReadingBase
    {
        [XmlIgnore]
        public override DataReadingsTypes DataReadingsType
        {
            get { return DataReadingsTypes.EnrollingDetectedListModel; }
        }

        [XmlElement("enrollingDetectedListModel")]
        public List<EnrollingDetectedListModel> EnrollingDetectedListModels { get; set; }
    }

    public class EnrollingDetectedListModel
    {
        public EnrollingDetectedListModel()
        {
        }

        public EnrollingDetectedListModel(string peerLdn, DateTime unixTime)
        {
            Bind(peerLdn, unixTime);
        }

        private void Bind(string peerLdn, DateTime unixTime)
        {
            PeerLdn = peerLdn;
            LocalTime = unixTime;
        }

        public string PeerLdn { get; set; }
        public DateTime LocalTime { get; set; }

        public string LocalTimeDescription
        {
            get
            {
                return LocalTime.ToLocalTime().ToString(DateTimeExtensions.FullDateTimeFormatString, Thread.CurrentThread.CurrentUICulture);
            }
        }

        public DateTime GetDisplayDateTime()
        {
            return LocalTime;
        }
    }
}
