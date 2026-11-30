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
    public class DLMSFirmwareEventLogCaptureObjectsForJanz : DLMSFirmwareEventLogCaptureObjects
    {
        public DLMSFirmwareEventLogCaptureObjectsForJanz(object[] rawValues)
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
                MetrologicalFirmwareVersion = ((byte[])RawValues[2]).ToASCIIDecodedStringEmptyIfNull();
            }
            catch
            {
                //nothing to do 
            }
            try
            {
                NonMetrologicalFirmwareVersion = ((byte[])RawValues[3]).ToASCIIDecodedStringEmptyIfNull();
            }
            catch
            {
                //nothing to do 
            }
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.Firmware; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get
            {
                var additionalData = new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>();

                if (!MetrologicalFirmwareVersion.IsNullOrEmpty())
                    additionalData.Add(DeviceEventAdditionalInfoKind.MetrologicalFirmwareVersion,
                                        new Tuple<object, object>(MetrologicalFirmwareVersion, null));

                if (!NonMetrologicalFirmwareVersion.IsNullOrEmpty())
                    additionalData.Add(DeviceEventAdditionalInfoKind.NonMetrologicalFirmwareVersion,
                                        new Tuple<object, object>(NonMetrologicalFirmwareVersion, null));

                return additionalData;
            }
        }
    }
}
