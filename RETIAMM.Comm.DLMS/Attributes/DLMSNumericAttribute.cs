using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes
{
    public abstract class DLMSNumericAttribute<T> : DLMSAttribute<T> where T : struct
    {
        public DLMSNumericAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSNumericAttribute(byte[] obis, int classID, int id, IDevice device, 
                                    MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            if (CanRead)
            {
                Value = (T)value;
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        public override T Value { get; protected set; }
    }

    public class DLMSByteAttribute : DLMSNumericAttribute<byte>
    {
        public DLMSByteAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateSimple(Value);
            }
        }
    }

    public class DLMSSByteAttribute : DLMSNumericAttribute<sbyte>
    {
        public DLMSSByteAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSSByteAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateSimple(Value);
            }
        }
    }

    public class DLMSBoolAttribute : DLMSNumericAttribute<bool>
    {
        public DLMSBoolAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSBoolAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateSimple(Value);
            }
        }
    }

    public class DLMSShortAttribute : DLMSNumericAttribute<short>
    {
        public DLMSShortAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSShortAttribute(byte[] obis, int classID, int id, IDevice device, 
                                    MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateSimple(Value);
            }
        }
    }

    public class DLMSUShortAttribute : DLMSNumericAttribute<ushort>
    {
        public DLMSUShortAttribute(byte[] obis, int classID, int id, IDevice device, 
                                    MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateSimple(Value);
            }
        }
    }

    public class DLMSUIntAttribute : DLMSNumericAttribute<uint>
    {
        public DLMSUIntAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSUIntAttribute(byte[] obis, int classID, int id, IDevice device, 
                                    MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateSimple(Value);
            }
        }
    }
}
