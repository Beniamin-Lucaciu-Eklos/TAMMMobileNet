using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSSynchronizationEventLogCaptureObjectsForJanz : DLMSSynchronizationEventLogCaptureObjects
    {
        public DLMSSynchronizationEventLogCaptureObjectsForJanz(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            EventCode = (byte)RawValues[1];

            try
            {
                FormerClock = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[2]).ToDateTime();
            }
            catch
            {
                //nothing to do 
            }
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.Synchronization; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get { return BuildAdditionalData(); }
        }

        private Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> BuildAdditionalData()
        {
            var additionalData = new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>();

            if (FormerClock.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.FormerClock,
                                    new Tuple<object, object>(FormerClock.Value, null));

            return additionalData;
        }
    }
}
