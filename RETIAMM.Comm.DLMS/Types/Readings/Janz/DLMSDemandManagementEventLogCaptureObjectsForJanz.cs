using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSDemandManagementEventLogCaptureObjectsForJanz : DLMSDemandManagementEventLogCaptureObjects
    {
        public DLMSDemandManagementEventLogCaptureObjectsForJanz(object[] rawValues)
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
                DeviceReadingSample sample = new DeviceReadingSample(DeviceReadingKind.ApparentPower);
                sample.Value = (uint)RawValues[2];
                sample.UnitMeasure = UnitMeasures.VA;
                sample.Representation = DeviceReadingRepresentation.Demand;
                sample.ApplyConversionIfNeeded();

                CurrentlyApparentPowerThreshold = sample.Value;
                CurrentlyApparentPowerThresholdUnitMeasure = sample.UnitMeasure;
            }
            catch
            {
                //nothing to do 
            }
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.DemandManagement; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get { return BuildAdditionalData(); }
        }

        private Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> BuildAdditionalData()
        {
            var additionalData = new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>();

            if (CurrentlyApparentPowerThreshold.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.CurrentlyApparentPowerThreshold,
                                    new Tuple<object, object>(CurrentlyApparentPowerThreshold.Value,
                                                                CurrentlyApparentPowerThresholdUnitMeasure.HasValue
                                                                ? CurrentlyApparentPowerThresholdUnitMeasure.Value
                                                                : (UnitMeasures?)null));

            return additionalData;
        }
    }
}
