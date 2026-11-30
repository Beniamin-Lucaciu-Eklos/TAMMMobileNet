using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class MeteringPointIDForJanzAttribute : PodBaseAttribute
    {
        public new int MaxLength = 20;

        public MeteringPointIDForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 1, 10, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MeteringPointIDForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = ParseStringOrByteValue(value).RemoveNullTerminator();

            if (!Value.IsNullOrEmpty())
                Value = Value.Trim();
        }

        public override DLMS.TypedValue TypedValue
        {
            get
            {
                return Value.ToOctetString(MaxLength);
            }
        }
    }
}