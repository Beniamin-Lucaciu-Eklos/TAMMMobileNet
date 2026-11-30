using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class WakeUpStrategyAttribute : CtrFieldBase<InboundData>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP1 };

        public WakeUpStrategyAttribute(IDevice device)
            : base(CTRObj.InboundDataCommunicationParameters, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(WakeUpStrategyAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = ((TerminaleExtraInfo)sr.InternalInfo).inboundData;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            InboundData newValue = new InboundData();

            TimeSpan startOfConventionalDay = GetTimespanGasOrDefault(valuesForWriting);
            if (valuesForWriting.AwakeningTime1.Value.Value < startOfConventionalDay)
            {
                TimeSpan minShift = new TimeSpan(0, 1, 0);
                valuesForWriting.AwakeningTime1.SetValue(startOfConventionalDay.Add(minShift));
            }
                

            TimeSpan delayTs = valuesForWriting.AwakeningTime1.Value.Value - startOfConventionalDay;

            newValue.Month = (byte)(valuesForWriting.SACCommunicationEnabled.Value ? 41 : 0);

            newValue.Delay = (ushort) delayTs.TotalSeconds;
            newValue.Retry = 3;
            newValue.Method = 0;

            SetValue(newValue);
        }

        private TimeSpan GetTimespanGasOrDefault(IDeviceValues store)
        {
            TimeSpan startOfConventionalDay = store.StartOfConventionalGasDay.Value != null
                                                ? store.StartOfConventionalGasDay.Value.Value
                                                : new TimeSpan(6, 0, 0);

            return startOfConventionalDay;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ushort delay = Value.Delay;
            TimeSpan startOfConventionalDay = GetTimespanGasOrDefault(valuesForReading);
            TimeSpan wakeUp; 
            if (delay != 0xFFFF)
            {
                TimeSpan shift = TimeSpan.FromSeconds(delay);
                wakeUp = startOfConventionalDay.Add(shift);
            } 
            else
            {
                wakeUp = startOfConventionalDay; //ritardo casuale all’interno di una finestra di 2 ore a partire da ora gas quindi considero ora gas
            }            

            valuesForReading.AwakeningTime1.SetValue(wakeUp);
            valuesForReading.SACCommunicationEnabled.SetValue(Value.Month != 0);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            valuesForReading.SACCommunicationEnabled.SetValue(valuesForWriting.SACCommunicationEnabled.Value, valuesForWriting.SACCommunicationEnabled.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
            valuesForReading.SACCommunicationEnabled.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Empty;  // TODO values.InboundData.ValueToString();
            return descriptiveValue;
        }

        public override InboundData Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            byte[] blob = InboundDataToByteArray(Value);
            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }

        private byte[] InboundDataToByteArray(InboundData value)
        {
            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
                byte[] result = new byte[5];

                result[0] = value.Month;
                result[1] = 1;
                result[2] = (byte)((value.Delay >> 16) & 0xff);
                result[3] = (byte)((value.Delay >> 8) & 0xff);
                result[4] = (byte)(value.Delay & 0xff);

                return result;
            }
            else if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                byte[] result = new byte[5];

                result[0] = value.Month;
                result[1] = (byte)((value.Delay >> 8) & 0xff);
                result[2] = (byte)(value.Delay & 0xff);

                result[3] = value.Method;
                result[4] = value.Retry;

                return result;
            }
            else
                throw new ArgumentException("Unsupported ProtocolVersion '" + Device.Model.ProtocolVersion.ToString() + "' for Auto Connect Calling Window Attribute");



           
        }
    }
}