using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;
using System.Text;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class WakeUpModemInListeningModeAttribute : CtrFieldBase<List<TimeSpan>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP_IN_LISTENING_MODE };
        
        public WakeUpModemInListeningModeAttribute(IDevice device)
            : base(CTRObj.WakeUp, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(WakeUpModemInListeningModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new List<TimeSpan>();

            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            StrategyWindow sw = sr.ConfigurazioneCorrente.WakeUpConfiguration;
            if (sw != null)
            {
                int hours = sw.TimeON / 3600;
                int mins = (sw.TimeON - hours * 3600) / 60;
                Value.Add(new TimeSpan(hours, mins, 0));
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            List<TimeSpan> newValue = new List<TimeSpan>();

            List<TimeSpan?> timeSpanList = new List<TimeSpan?>
            {
                valuesForWriting.AwakeningTime1.Value,
                valuesForWriting.AwakeningTime2.Value,
                valuesForWriting.AwakeningTime3.Value,
                valuesForWriting.AwakeningTime4.Value
            };

            foreach (TimeSpan? ts in timeSpanList)
            {
                if (ts != null)
                    newValue.Add(ts.Value);
            }

            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            int count = Value != null ? Value.Count : 0;
            valuesForReading.AwakeningTime1.SetValue(count > 0 ? Value[0] : (TimeSpan?)null, ValueException);
            valuesForReading.AwakeningTime2.SetValue(count > 1 ? Value[1] : (TimeSpan?)null, ValueException);
            valuesForReading.AwakeningTime3.SetValue(count > 2 ? Value[2] : (TimeSpan?)null, ValueException);
            valuesForReading.AwakeningTime4.SetValue(count > 3 ? Value[3] : (TimeSpan?)null, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            valuesForReading.AwakeningTime2.SetValue(valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime2.ValueException);
            valuesForReading.AwakeningTime3.SetValue(valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime3.ValueException);
            valuesForReading.AwakeningTime4.SetValue(valuesForWriting.AwakeningTime4.Value, valuesForWriting.AwakeningTime4.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime2.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime3.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime4.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            StringBuilder sb = new StringBuilder();
            int count = Value != null ? Value.Count : 0;

            for (int i = 0; i < count; i++)
            {
                sb.Append(string.Format("AwakeningTime{0}={1}", i + 1, Value[i].ToString()));
                if (i < count - 1)
                    sb.Append(", ");
            }

            return sb.ToString();
        }

        public override List<TimeSpan> Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            byte[] blob = ValueToTimeArray(Value);

            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }

        private byte[] ValueToTimeArray(List<TimeSpan> Value)
        {
            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
                TimeSpan ts = new TimeSpan(0, 0, 0);
                if (Value.Count > 0)
                    ts = Value[0];
                byte hour = Convert.ToByte(ts.Hours);
                byte minute = Convert.ToByte(ts.Minutes);
                byte[] result = new byte[21];

                // on 300s
                int index = 1;
                result[index] = 1; // wrd.setObjectsElementAtIndex(new UByte(1), i++);
                result[++index] = 44; //wrd.setObjectsElementAtIndex(new UByte(44), i++);

                // off
                result[++index] = 0xff;// wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);
                result[++index] = 0xff;// wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);

                // feriale (8bytes)
                result[++index] = hour;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = minute;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);

                // festivo (8bytes)
                result[++index] = hour;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = minute;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = 0x00;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);

                return result;
            }
            else if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                TimeSpan ts = new TimeSpan(0, 0, 0);
                if (Value.Count > 0)
                    ts = Value[0];
                byte hour = Convert.ToByte(ts.Hours);
                byte minute = Convert.ToByte(ts.Minutes);
                byte[] result = new byte[17];

                // on 300s
                int index = 0;
                result[index] = 0x01; // wrd.setObjectsElementAtIndex(new UByte(1), i++);
                result[++index] = 0x44; //wrd.setObjectsElementAtIndex(new UByte(44), i++);

                // off
                result[++index] = 0xff;// wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);
                result[++index] = 0xff;// wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);

                // p-mese
                result[++index] = 0xff;//wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);
                result[++index] = 0xff;//wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);
                result[++index] = 0xff;// wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);
                result[++index] = 0xff;//wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);

                // mode
                result[++index] = 0xff;//wrd.setObjectsElementAtIndex(new UByte(0xFF), i++);
                result[++index] = hour;//wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = minute;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x17;//wrd.setObjectsElementAtIndex(new UByte(23), i++);
                result[++index] = 0x3b;//wrd.setObjectsElementAtIndex(new UByte(59), i++);
                result[++index] = hour;// wrd.setObjectsElementAtIndex(new UByte(infos[0]), i++);
                result[++index] = minute;//wrd.setObjectsElementAtIndex(new UByte(infos[1]), i++);
                result[++index] = 0x17;//wrd.setObjectsElementAtIndex(new UByte(23), i++);
                result[++index] = 0x3b;//wrd.setObjectsElementAtIndex(new UByte(59), i++);

                return result;
            }
            else
                throw new ArgumentException("Unsupported ProtocolVersion '" + Device.Model.ProtocolVersion.ToString() + "' for Auto Connect Calling Window Attribute");
        }
    }
}