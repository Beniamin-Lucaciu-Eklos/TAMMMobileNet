using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.Types;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class AnContAttribute : CtrFieldBase<AnContParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SN_ANCONT, ModelParam.SIZE_CONT };

        private static float DefaultCalibro = Calibro.G25.MaxFlow();

        public AnContAttribute(IDevice device)
            : base(CTRObj.An_CONT, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AnContAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            float deviceSize = 0;
            float.TryParse((((TerminaleExtraInfo)sr.InternalInfo).Calibro), out deviceSize); //Potrebbe non essere settato
            Value = new AnContParameters();
            Value.AssociatedMeterSerialNumber = ((TerminaleExtraInfo)sr.InternalInfo).MatricolaCont;
            if (deviceSize > 0)
                Value.AssociatedMeterSize = deviceSize;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AssociatedMeterSerialNumber.SetValue(Value.AssociatedMeterSerialNumber, ValueException);
            valuesForReading.AssociatedMeterSize.SetValue(Value.ParseMeterSize(), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AssociatedMeterSerialNumber.SetValue(Value.AssociatedMeterSerialNumber, valuesForWriting.AssociatedMeterSerialNumber.ValueException);
            valuesForReading.AssociatedMeterSize.SetValue(Value.ParseMeterSize(), valuesForWriting.AssociatedMeterSize.ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            AnContParameters newValue = new AnContParameters();

            newValue.AssociatedMeterSerialNumber = valuesForWriting.AssociatedMeterSerialNumber.IsValid ? valuesForWriting.AssociatedMeterSerialNumber.Value : valuesForReading.AssociatedMeterSerialNumber.Value;
            newValue.AssociatedMeterSize = valuesForWriting.AssociatedMeterSize.IsValid ? valuesForWriting.AssociatedMeterSize.Value.MaxFlow() : (valuesForReading.AssociatedMeterSize.IsValid ? valuesForReading.AssociatedMeterSize.Value.MaxFlow() : DefaultCalibro);
            SetValue(newValue);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AssociatedMeterSerialNumber.Invalidate(exInvalidate);
            valuesForReading.AssociatedMeterSize.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Format("{0} - {1}", Value.AssociatedMeterSerialNumber, Value.AssociatedMeterSize.ValueToString());
            return descriptiveValue;
        }

        public override AnContParameters Value { get; protected set; }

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
            blob.AddRange(Encoding.ASCII.GetBytes("Axxx")); //Tipo generico
            byte[] valueBlob = Value.AssociatedMeterSize.HasValue ? CtrHelper.GetByteArray(Value.AssociatedMeterSize.Value) : new byte[] { 0, 1, 1 };
            blob.AddRange(valueBlob);
            blob.AddRange(Encoding.ASCII.GetBytes(Value.AssociatedMeterSerialNumber));
            GeneralPacket gp = PacketBuilder.BuildSetPack(Device.Model, ObjID, blob.ToArray(), isFirstSet, isLastSet, 0);
            return gp;
        }
    }
}
