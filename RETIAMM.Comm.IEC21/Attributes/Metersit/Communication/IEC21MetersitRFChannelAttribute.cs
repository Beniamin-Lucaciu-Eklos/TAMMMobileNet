using DBEnum;
using RETIAMM.Comm.IEC21.Helpers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitRFChannelAttribute : IEC21DeviceField<PhysicalChannels?>
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_CHANNEL_PLAN };

        private const string Channel_1a = "020501";
        private const string Channel_1b = "020502";
        private const string Channel_2a = "010503";
        private const string Channel_2b = "010504";
        private const string Channel_3a = "020505";
        private const string Channel_3b = "020506";

        public IEC21MetersitRFChannelAttribute(IDevice device)
            : base(7004, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitRFChannelAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            string channelValue = value[0];

            if (Channel_1a == channelValue)
                Value = PhysicalChannels.Channel_1a;
            else if (Channel_1b == channelValue)
                Value = PhysicalChannels.Channel_1b;
            else if (Channel_2a == channelValue)
                Value = PhysicalChannels.Channel_2a;
            else if (Channel_2b == channelValue)
                Value = PhysicalChannels.Channel_2b;
            else if (Channel_3a == channelValue)
                Value = PhysicalChannels.Channel_3a;
            else if (Channel_3b == channelValue)
                Value = PhysicalChannels.Channel_3b;
            else
                Value = null;
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string value = null;

                if (Value == PhysicalChannels.Channel_1a)
                    value = Channel_1a;
                else if (Value == PhysicalChannels.Channel_1b)
                    value = Channel_1b;
                if (Value == PhysicalChannels.Channel_2a)
                    value = Channel_2a;
                else if (Value == PhysicalChannels.Channel_2b)
                    value = Channel_2b;
                if (Value == PhysicalChannels.Channel_3a)
                    value = Channel_3a;
                else if (Value == PhysicalChannels.Channel_3b)
                    value = Channel_3b;

                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, value);
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.RFChannel.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.RFChannel.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.RFChannel.Invalidate(exInvalidate);
        }

        public override PhysicalChannels? Value { get; protected set; }
    }
}
