using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Globalization;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class ClockAndTimeZoneMethod : CtrFieldBase<ClockAndTimeZoneParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CLOCK };
        private int _stato = 0;

        public ClockAndTimeZoneMethod(IDevice device)
            : base(CTRObj.ClockLongFormat, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockAndTimeZoneMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = new ClockAndTimeZoneParameters();

            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value.Clock = sr.InternalInfo.clockValue.When;

            KnownTimeZoneValues tzone = KnownTimeZoneValues.GMTStandardTime;

            switch (sr.InternalInfo.clockValue.Gmt)
            {
                case -4:
                    tzone = KnownTimeZoneValues.PacificSAStandardTime;
                    break;
                case 0:
                    tzone = KnownTimeZoneValues.GMTStandardTime;
                    break;
                case 1:
                    tzone = KnownTimeZoneValues.WEuropeStandardTime;
                    break;
                case 2:
                    tzone = KnownTimeZoneValues.FLEStandardTime;
                    break;
                case 3:
                    tzone = KnownTimeZoneValues.RussianStandardTime;
                    break;
                case 5:
                    tzone = KnownTimeZoneValues.WestAsiaStandardTime;
                    break;
                case 8:
                    tzone = KnownTimeZoneValues.ChinaStandardTime;
                    break;
            }

            this.Value.TimeZone = tzone;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            byte? byStatus = CtrHelper.RemapStatus(valuesForReading.Status.Value);
            _stato = byStatus.HasValue ? byStatus.Value : CtrHelper.RemapStatus(DeviceStatus.Normal).Value;

            if (valuesForWriting.TimeZone.Value == null)
                valuesForWriting.TimeZone.Value = KnownTimeZoneValues.WEuropeStandardTime;

            ClockAndTimeZoneParameters newValue = new ClockAndTimeZoneParameters();
            newValue.Clock = valuesForWriting.LocalTime.Value;
            newValue.TimeZone = valuesForWriting.TimeZone.Value;

            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalTime.SetValue(Value.Clock, ValueException);
            valuesForReading.TimeZone.SetValue(Value.TimeZone, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalTime.SetValue(valuesForWriting.LocalTime.Value, valuesForWriting.LocalTime.ValueException);
            valuesForReading.TimeZone.SetValue(valuesForWriting.TimeZone.Value, valuesForWriting.TimeZone.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalTime.Invalidate(exInvalidate);
            valuesForReading.TimeZone.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.TimeZone.ValueToString(false);
            return descriptiveValue;
        }

        public override ClockAndTimeZoneParameters Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }

        public override List<CTRPacket> RetrieveExecPacket()
        {
            int hourDelay = 1;

            if (this.Value != null && this.Value.TimeZone != null)
            {
                switch (this.Value.TimeZone)
                {
                    case KnownTimeZoneValues.WEuropeStandardTime:
                        hourDelay = 1;
                        break;
                    case KnownTimeZoneValues.FLEStandardTime:
                        hourDelay = 2;
                        break;
                    case KnownTimeZoneValues.GMTStandardTime:
                        hourDelay = 0;
                        break;
                    case KnownTimeZoneValues.ChinaStandardTime:
                        hourDelay = 8;
                        break;
                    case KnownTimeZoneValues.IranStandardTime:
                    case KnownTimeZoneValues.RussianStandardTime:
                        hourDelay = 3; // il CTR prevede solo le ore di ritardo, quindi mettiamo solo la parte intera
                        break;
                    case KnownTimeZoneValues.PacificSAStandardTime:
                    case KnownTimeZoneValues.SAWesternStandardTime:
                        hourDelay = -4;
                        break;
                    case KnownTimeZoneValues.WestAsiaStandardTime:
                        hourDelay = 5;
                        break;
                }
            }

            string value = String.Join(",", _stato, hourDelay.ToString(CultureInfo.InvariantCulture));

            return PacketBuilder.BuildExecPackets(this.Device.Model, value, ObjID);
        }
    }
}