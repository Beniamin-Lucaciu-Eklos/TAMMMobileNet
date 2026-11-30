using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices.Readings;
using System.Threading;
using DBEnum;
using System.Windows.Media;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Common.Extensions;
using System.Xml.Serialization;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.BL.Devices.Readings
{
    [Serializable, XmlRoot("readingEventLogs")]
    public class ReadingEventLogXmlArray : DataReadingBase
    {
        [XmlIgnore]
        public override DataReadingsTypes DataReadingsType
        {
            get { return DataReadingsTypes.EventLog; }
        }

        [XmlElement("readingEventLog")]
        public List<ReadingEventLog> ReadingEventLogs { get; set; }
    }

    public class ReadingEventLog
    {
        public ReadingEventLog()
        {
        }

        public ReadingEventLog(byte eventCode, DateTime unixTime)
        {
            Initialize(eventCode, unixTime);
        }

        private void Initialize(byte eventCode, DateTime unixTime)
        {
            UnixTime = unixTime;

            DLMSDeviceEventsInfo deviceEventsInfo = DLMSDeviceEventsInfo.GetDeviceEventsInfo(eventCode);
            string dlmsUnitsEventCodeLocalized = GetDlmsUnitsEventCodeLocalized(deviceEventsInfo, eventCode);

            if (deviceEventsInfo != null)
            {
                DeviceEventLevel eventLevel = deviceEventsInfo.EventLevel;
                Bind(dlmsUnitsEventCodeLocalized, eventLevel);
            }
            else
                Bind(dlmsUnitsEventCodeLocalized, DeviceEventLevel.LEVEL_INFO);
        }

        private void Bind(string dlmsUnitsEventCodeLocalized, DeviceEventLevel eventLevel)
        {
            DLMSUnitsEventCodeLocalized = dlmsUnitsEventCodeLocalized;

            LevelSymbol = DBEnum<DeviceEventLevel>.GetDBValue(eventLevel);

            switch (eventLevel)
            {
                case DeviceEventLevel.LEVEL_INFO:
                    LevelSymbolBackgroundColorBrush = Resources.ResourcesHelper.FindResourceAs<SolidColorBrush>("AndroidEventInfo");
                    break;
                case DeviceEventLevel.LEVEL_WARNING:
                    LevelSymbolBackgroundColorBrush = Resources.ResourcesHelper.FindResourceAs<SolidColorBrush>("AndroidEventWarning");
                    break;
                case DeviceEventLevel.LEVEL_ERROR:
                    LevelSymbolBackgroundColorBrush = Resources.ResourcesHelper.FindResourceAs<SolidColorBrush>("AndroidEventError");
                    break;
                default:
                    break;
            }
        }

        public string LevelSymbol { get; set; }

        [XmlIgnore]
        public SolidColorBrush LevelSymbolBackgroundColorBrush { get; set; }

        public DateTime UnixTime { get; set; }

        public string DLMSUnitsEventCodeLocalized { get; set; }

        public string LocalTimeDescription
        {
            get
            {
                return UnixTime.ToLocalTime()
                  .ToString(DateTimeExtensions.FullDateTimeFormatString, Thread.CurrentThread.CurrentUICulture);
            }
        }

        public DateTime GetDisplayDateTime()
        {
            return UnixTime;
        }

        public static string GetDlmsUnitsEventCodeLocalized(DLMSDeviceEventsInfo dlmsDeviceEventsInfo, byte eventCode)
        {
            string localizedDBDescription = Resources.Client.ResourcesHelper.FindResourceString("Unknown");

            if (dlmsDeviceEventsInfo != null)
                localizedDBDescription = RETIAMM.Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(dlmsDeviceEventsInfo.DLMSUnitsEventCode);

            string dlmsUnitsEventCodeLocalized = string.Format("{0} ({1})", localizedDBDescription, eventCode);
            return dlmsUnitsEventCodeLocalized;
        }
    }
}
