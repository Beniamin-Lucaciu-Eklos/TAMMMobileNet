using DBEnum;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Media;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System.Xml.Serialization;
using RETIAMM.Contracts.Devices.Readings;

namespace RETIAMM.BL.Devices.Readings
{
    [Serializable, XmlRoot("readingCtrMetrologicalEvents")]
    public class ReadingCtrMetrologicalEventXmlArray : DataReadingBase
    {
        [XmlIgnore]
        public override DataReadingsTypes DataReadingsType
        {
            get { return DataReadingsTypes.CtrMetrologicalEvent; }
        }

        [XmlElement("readingCtrMetrologicalEvent")]
        public List<ReadingCtrMetrologicalEvent> ReadingCtrMetrologicalEvents { get; set; }
    }

    public class ReadingCtrMetrologicalEvent
    {
        public ReadingCtrMetrologicalEvent()
        {
        }

        public ReadingCtrMetrologicalEvent(MeterEvent meterEvent, DeviceModelNames model)
        {
            Initialize(meterEvent, model);
        }

        private void Initialize(MeterEvent meterEvent, DeviceModelNames model)
        {
            MeterEvent = meterEvent;
            LocalTime = meterEvent.DataEvento;

            string eventCode = meterEvent.HexEvento ?? string.Empty;

            CTRDeviceEventsInfo deviceEventsInfo = null;
            CTRDeviceEventsInfo.GetCTREventList().TryGetValue(eventCode, out deviceEventsInfo);

            if (deviceEventsInfo == null)
            {
                switch (model)
                {
                    case DeviceModelNames.FIORENTINI_HM:
                    case DeviceModelNames.TECNOSYSTEM_CUBO:
                        CTRDeviceEventsInfo.GetCTRFiotecEventList().TryGetValue(eventCode, out deviceEventsInfo);
                        break;

                    case DeviceModelNames.FIORENTINI_EXPLORER_PLUS:
                    case DeviceModelNames.FIORENTINI_EXPLORER_MINI:
                    case DeviceModelNames.FIORENTINI_EXPLORER_ZERO:
                        CTRDeviceEventsInfo.GetCTRV2FiotecEventList().TryGetValue(eventCode, out deviceEventsInfo);
                        break;

                    case DeviceModelNames.TECNOSYSTEM_PITAGORA:
                        CTRDeviceEventsInfo.GetCTRTecnosystemEventList().TryGetValue(eventCode, out deviceEventsInfo);
                        break;

                    case DeviceModelNames.METERITALIA_ECOR4:
                    case DeviceModelNames.METERITALIA_ECOR3:
                        CTRDeviceEventsInfo.GetCTRCplEcorEventList().TryGetValue(eventCode, out deviceEventsInfo);
                        break;

                    case DeviceModelNames.CPL_CONCORDIA_EGX:
                        CTRDeviceEventsInfo.GetCTRCplEgEventList().TryGetValue(eventCode, out deviceEventsInfo);
                        break;

                    case DeviceModelNames.ELGAS_PICO_ELCOR_G16:
                        CTRDeviceEventsInfo.GetCTRElgasPicoelcorEventList().TryGetValue(eventCode, out deviceEventsInfo);
                        break;

                }
            }

            if (deviceEventsInfo != null)
            {
                DeviceEventLevel eventLevel = deviceEventsInfo.EventLevel;
                string localized = RETIAMM.Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(deviceEventsInfo.CTRUnitsEventCode);
                string ctrUnitsEventCodeFormatted = string.Format("{0} ({1})", localized, eventCode);

                Bind(ctrUnitsEventCodeFormatted, eventLevel);
            }
            else
                Bind(Resources.Client.ResourcesHelper.FindResourceString("Unknown"), DeviceEventLevel.LEVEL_INFO);
        }

        private void Bind(string ctrUnitsEventCodeFormatted, DeviceEventLevel eventLevel)
        {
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

            CTRUnitsEventCodeFormatted = EventDescription = ctrUnitsEventCodeFormatted;
        }

        public string LevelSymbol { get; set; }

        [XmlIgnore]
        public SolidColorBrush LevelSymbolBackgroundColorBrush { get; set; }

        [XmlIgnore]
        public MeterEvent MeterEvent { get; set; }

        public string EventDescription { get; set; }

        public string CTRUnitsEventCodeFormatted { get; set; }

        public DateTime LocalTime { get; set; }

        public string LocalTimeDescription
        {
            get
            {
                return LocalTime.ToString(DateTimeExtensions.FullDateTimeFormatString);
            }
        }

        public DateTime GetDisplayDateTime()
        {
            return LocalTime;
        }
    }
}