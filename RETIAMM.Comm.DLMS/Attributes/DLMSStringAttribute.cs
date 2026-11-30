using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes
{
    public abstract class DLMSStringAttribute : DLMSAttribute<string>
    {
        public DLMSStringAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSStringAttribute(byte[] obis, int classID, int id, bool canRead, DLMSReadMode readMode, DeviceFieldWriteMode writeMode, IDevice device)
            : base(obis, classID, id, canRead, readMode, writeMode, device)
        {
        }

        public DLMSStringAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = ParseStringOrByteValue(value);
        }

        protected string ParseStringOrByteValue(object value)
        {
            string parsedValue;

            if (value is byte[])
                parsedValue = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
            else
                parsedValue = (string)value;

            return parsedValue;
        }

        public override string Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }

    public class DLMSOctetStringAttribute : DLMSStringAttribute
    {
        public DLMSOctetStringAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSOctetStringAttribute(byte[] obis, int classID, int id, bool canRead, DLMSReadMode readMode, DeviceFieldWriteMode writeMode, IDevice device)
            : base(obis, classID, id, canRead, readMode, writeMode, device)
        {
        }

        public DLMSOctetStringAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
           : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return Value.ToOctetString();
            }
        }
    }
}