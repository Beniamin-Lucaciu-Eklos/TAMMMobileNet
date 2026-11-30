using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace RETIAMM.BL.Devices.Readings
{
    public class ReadingDeviceEvent
    {
        IDeviceModel Model;

        public ReadingDeviceEvent(IDeviceModel model)
        {
            Model = model;
        }

        public ReadingDeviceEvent(IDeviceModel model, DeviceEvent deviceEvent)
: this(model)
        {
            Initialize(deviceEvent);
        }

        private void Initialize(DeviceEvent deviceEvent)
        {
            UnixTime = deviceEvent.Timestamp;
            string description = string.Empty;

            if(Model.Name == DeviceModelNames.JANZ_B2801R2R4LRF_NBIOT || Model.Name == DeviceModelNames.JANZ_C3801R4LRF_NBIOT)
            {
                byte eventCode;
                byte.TryParse(deviceEvent.Code, out eventCode);
                DLMSJanzDeviceEventsInfo deviceEventsInfo = DLMSJanzDeviceEventsInfo.GetDeviceEventsInfo(deviceEvent.Kind, eventCode);
                description = GetJanzEventCodeLocalized(deviceEventsInfo, eventCode);
            }

            LocalizedDescription = description;
        }

        public DateTime UnixTime { get; set; }

        public string LocalizedDescription { get; set; }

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

        public static string GetJanzEventCodeLocalized(DLMSJanzDeviceEventsInfo dlmsDeviceEventsInfo, byte eventCode)
        {
            string localizedDBDescription = Resources.Client.ResourcesHelper.FindResourceString("Unknown");

            if (dlmsDeviceEventsInfo != null)
                localizedDBDescription = RETIAMM.Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(dlmsDeviceEventsInfo.EventCode, dlmsDeviceEventsInfo.SubGroup.ToString());

            string dlmsUnitsEventCodeLocalized = string.Format("{0} ({1})", localizedDBDescription, eventCode);
            return dlmsUnitsEventCodeLocalized;
        }
    }
}
