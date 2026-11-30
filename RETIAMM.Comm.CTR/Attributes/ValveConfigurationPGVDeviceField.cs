using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class ValveConfigurationPGVDeviceField : CtrFieldBase<string>
    {
        public const int PinMinLength = 4;

        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_CONFIGURATION_PGV };
        
        public ValveConfigurationPGVDeviceField(IDevice device)
            : base(CTRObj.PGV, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.SimPin.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.SimPin.Value;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            List<byte> blob = new List<byte>();
            string newPin = Value;

            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
            }
            else if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                short tipo = 0;
           
                ParametriGestioneValvola par = new ParametriGestioneValvola();
                par.Tipo = tipo;
                par.GiorniNc = 10;//this.value.numberOfDaysWithoutCommsThreshold;
                par.TentFr = 20;//this.value.valveTamperingAttemptsThreshold;
                par.TpsBatt = 10;
                par.T = 1000;//this.value.testDuration;
                par.Ql = 20;//this.value.gasFlow;
                par.Tent = 3;
                par.Tent_pssw = 16;

                blob.Add((byte)((par.Tipo >> 8) & 0xff));
                blob.Add((byte)(par.Tipo & 0xff));

                blob.Add((byte)par.GiorniNc);
                blob.Add((byte)par.TentFr);
                blob.Add((byte)0);
                blob.Add((byte)par.TpsBatt);
                blob.Add((byte)0);
                blob.Add((byte)0);
                blob.Add((byte)0);
                blob.Add((byte)0);
                blob.Add((byte)0);
                blob.Add((byte)0);
                blob.Add((byte)0);
                blob.Add((byte)0);
                blob.Add(((byte)((par.T >> 8) & 0xff)));
                blob.Add((byte)(par.T & 0xff));
                blob.Add((byte)((par.Ql >> 8) & 0xff));
                blob.Add((byte)(par.Ql & 0xff));
                blob.Add((byte)par.Tent);
                blob.Add((byte)par.Tent_pssw);
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + Device.Model.ProtocolVersion.ToString() + "' for Pin Attribute");

            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob.ToArray(), isFirstSet, isLastSet);
            return gp;
        }
    }
}