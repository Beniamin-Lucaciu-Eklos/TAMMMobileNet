using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes
{
    public class DLMSTimeAttribute : DLMSAttribute<TimeSpan>
    {
        public DLMSTimeAttribute(DLMSDateTimeProtocolMode protocolMode, byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
            this.ProtocolMode = protocolMode;
        }

        public DLMSTimeAttribute(DLMSDateTimeProtocolMode protocolMode, byte[] obis, int classID, int id, bool canRead, 
                                    DLMSReadMode readMode, DeviceFieldWriteMode writeMode, IDevice device)
            : base(obis, classID, id, canRead, readMode, writeMode, device)
        {
            this.ProtocolMode = protocolMode;
        }

        public DLMSTimeAttribute(DLMSDateTimeProtocolMode protocolMode, byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
            this.ProtocolMode = protocolMode;
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                DLMSDateTime dtDlms = new DLMSDateTime(Value, DLMSDateTimeFormat.Time);

                switch (ProtocolMode)
                {
                    case DLMSDateTimeProtocolMode.AsDateTimeFormat:
                        return TSM.DLMS.TypedValue.CreateTime((byte)Value.Hours, (byte)Value.Minutes, (byte)Value.Seconds, 0);

                    case DLMSDateTimeProtocolMode.AsOctetString:
                        return new DLMSDateTime(Value, DLMSDateTimeFormat.Time).GetBytes().ToOctetString();

                    case DLMSDateTimeProtocolMode.AsSecondsInUShort:
                        return TSM.DLMS.TypedValue.CreateSimple(Convert.ToUInt16(Value.TotalSeconds));

                    default:
                        throw new ArgumentException("ProtocolMode " + ProtocolMode.ToString());
                }
            }
        }

        protected override void OnAcquireValue(object value)
        {
            if (CanRead)
            {
                switch (ProtocolMode)
                {
                    case DLMSDateTimeProtocolMode.AsDateTimeFormat:
                    case DLMSDateTimeProtocolMode.AsOctetString:
                        DLMSDateTime dtDlms = new DLMSDateTime((byte[])value);
                        Value = new TimeSpan(dtDlms.Value.Hour, dtDlms.Value.Minute, dtDlms.Value.Second);
                        break;

                    case DLMSDateTimeProtocolMode.AsSecondsInUShort:
                        Value = TimeSpan.FromSeconds((ushort)value);
                        break;

                    default:
                        throw new ArgumentException("ProtocolMode " + ProtocolMode.ToString());
                }
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        public override TimeSpan Value { get; protected set; }

        public DLMSDateTimeProtocolMode ProtocolMode { get; protected set; }
    }
}
