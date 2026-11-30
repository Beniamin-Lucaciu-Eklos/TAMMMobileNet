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
    public class DLMSPowerQualityEventLogCaptureObjectsForJanz : DLMSPowerQualityEventLogCaptureObjects
    {
        public DLMSPowerQualityEventLogCaptureObjectsForJanz(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            EventCode = (byte)RawValues[1];
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.QualityOfService; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Start; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get { return new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>(); }
        }

    }
}
