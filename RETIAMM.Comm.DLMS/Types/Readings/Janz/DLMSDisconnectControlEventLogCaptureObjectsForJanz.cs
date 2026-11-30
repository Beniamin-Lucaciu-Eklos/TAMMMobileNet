using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSDisconnectControlEventLogCaptureObjectsForJanz : DLMSDisconnectControlEventLogCaptureObjects
    {
        public DLMSDisconnectControlEventLogCaptureObjectsForJanz(object[] rawValues)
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
                PreviousValveControlState = (ValveControlStateValues)RawValues[2];
            }
            catch
            { 
                //nothing to do 
            }

            try
            {
                CurrentValveControlState = (ValveControlStateValues)RawValues[3];
            }
            catch
            {
                //nothing to do 
            }

            try
            {
                DeviceReadingSample sample = new DeviceReadingSample(DeviceReadingKind.ApparentPower);
                sample.Value = (uint)RawValues[4];
                sample.UnitMeasure = UnitMeasures.VA;
                sample.Representation = DeviceReadingRepresentation.Demand;
                sample.ApplyConversionIfNeeded();

                CurrentlyActivePowerThreshold = sample.Value;
                CurrentlyActivePowerThresholdUnitMeasure = sample.UnitMeasure;
            }
            catch
            {
                //nothing to do 
            }
        }

        protected override string ID { get { return UnixSeconds.ToString(CultureInfo.InvariantCulture); } }

        protected override DeviceEventKind Kind { get { return DeviceEventKind.DisconnectControl; } }

        protected override DeviceEventRaiseKind RaiseKind { get { return DeviceEventRaiseKind.Instant; } }

        protected override Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData
        {
            get { return BuildAdditionalData(); }
        }

        private Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> BuildAdditionalData()
        {
            var additionalData = new Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>>();

            if (PreviousValveOutputState.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.PreviousValveOutputState,
                                    new Tuple<object, object>(PreviousValveOutputState.Value, null));

            if (CurrentValveOutputState.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.CurrentValveOutputState,
                                    new Tuple<object, object>(CurrentValveOutputState.Value, null));

            if (PreviousValveControlState.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.PreviousValveControlState,
                                    new Tuple<object, object>(PreviousValveControlState.Value, null));

            if (CurrentValveControlState.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.CurrentValveControlState,
                                    new Tuple<object, object>(CurrentValveControlState.Value, null));

            if (CurrentlyActivePowerThreshold.HasValue)
                additionalData.Add(DeviceEventAdditionalInfoKind.CurrentlyActivePowerThreshold,
                                    new Tuple<object, object>(CurrentlyActivePowerThreshold.Value,
                                                                CurrentlyActivePowerThresholdUnitMeasure.HasValue
                                                                ? CurrentlyActivePowerThresholdUnitMeasure.Value
                                                                : (UnitMeasures?)null));

            return additionalData;
        }
    }
}
