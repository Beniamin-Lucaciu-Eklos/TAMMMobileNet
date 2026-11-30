using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public abstract class DLMSEventLogCaptureObjectsBase : EventCaptureObjects
    {
        public DLMSEventLogCaptureObjectsBase(object[] rawValues)
            : base(rawValues)
        {
        }

        public override DeviceEvent ToDeviceEvent()
        {
            DeviceEvent item = new DeviceEvent(Kind)
            {
                ID = this.ID,
                Timestamp = UnixTime,
                Code = EventCode.ToString(CultureInfo.InvariantCulture),
                RaiseKind = this.RaiseKind,
                RawData = RawValues,
                AdditionalData = this.AdditionalData
            };

            return item;
        }

        protected abstract string ID { get; }

        protected abstract DeviceEventKind Kind { get; }

        protected abstract DeviceEventRaiseKind RaiseKind { get; }

        protected abstract Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData { get; }
    }
}
