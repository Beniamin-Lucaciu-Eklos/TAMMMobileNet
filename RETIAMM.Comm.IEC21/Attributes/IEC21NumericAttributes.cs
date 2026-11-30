using RETIAMM.Comm.IEC21.Helpers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes
{
    public abstract class IEC21ByteArrayAttribute : IEC21DeviceField<byte[]>
    {
        public IEC21ByteArrayAttribute(int register, IDevice device, params ModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            Value = value != null ? value[0].HexStringToByteArray() : null;
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value.ToHexString());
                return tv;
            }
        }

        public override byte[] Value { get; protected set; }
    }
}