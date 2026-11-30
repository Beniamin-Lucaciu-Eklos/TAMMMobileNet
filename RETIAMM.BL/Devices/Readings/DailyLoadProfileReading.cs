using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;

namespace RETIAMM.BL.Devices.Readings
{
    [Serializable, XmlRoot("dailyLoadProfileReadings")]
    public class DailyLoadProfileXmlArray : DataReadingBase
    {
        [XmlIgnore]
        public override DataReadingsTypes DataReadingsType
        {
            get { return DataReadingsTypes.DailyLoadProfile; }
        }

        [XmlElement("dailyLoadProfileReading")]
        public List<DailyLoadProfileReading> DailyLoadProfileReadings { get; set; }
    }

    public class DailyLoadProfileReading
    {
        public double VolumeUnitMeasure { get; set; }
        public double TotalVolumeUnderAlarmUnitMeasure { get; set; }
        public DateTime LocalTime { get; set; }

        public string VolumeUnitMeasureDescription
        {
            get
            {
                string format = RETIAMM.Resources.Client.ResourcesHelper.FindResourceString("VolumeUnitMeasureCustomFormat");
                return string.Format(format, UIExtensions.FormatAsUIVolume(this.VolumeUnitMeasure));
            }
        }

        public string TotalVolumeUnderAlarmUnitMeasureDescription
        {
            get
            {
                string format = RETIAMM.Resources.Client.ResourcesHelper.FindResourceString("TotalVolumeUnderAlarmUnitMeasureCustomFormat");
                return string.Format(format, UIExtensions.FormatAsUIVolume(this.TotalVolumeUnderAlarmUnitMeasure));
            }
        }

        public string LocalTimeDescription
        {
            get { return LocalTime.ToString(DateTimeExtensions.IT_DateTimeFormat, Thread.CurrentThread.CurrentUICulture); }
        }

        public DateTime GetDisplayDateTime()
        {
            return LocalTime;
        }
    }
}