using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM.Enigma;
using RETIAMM.Contracts;
using TSM;
using System.Diagnostics;
using RETIAMM.Common;
using RETIAMM.Comm.Enigma.Types;

namespace RETIAMM.Comm.Enigma
{
    public abstract class EnigmaFieldBase : DeviceField, IWriteable, IReadable
    {
        public EnigmaFieldBase(byte structureID, DeviceFieldWriteMode writeMode, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
            StructureID = structureID;
            WriteMode = writeMode;
            ValueException = new MissingValueException();

            string formattedInfos = string.Format(CultureInfo.InvariantCulture, "Structure:0x{0}",
                                            StructureID.ToString("X2"));
            Name = string.Format(CultureInfo.InvariantCulture, "{0} {1}", GetType().Name.Replace("Attribute", string.Empty), formattedInfos);
        }

        public abstract void ReadFrom(DatagramStream src);

        public abstract void WriteTo(DatagramStream dst);

        public byte StructureID { get; private set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public abstract class EnigmaFieldBase<T> : EnigmaFieldBase, IDeviceField<T> where T : IEnigmaStructure
    {
        public EnigmaFieldBase(byte structureID, DeviceFieldWriteMode writeMode, IDevice device,
                                MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(structureID, writeMode, device, microOpeParam, modelParams)
        {
        }

        public sealed override void AcquireValue(object value)
        {
            ValueException = null;
        }

        public virtual void SetValue(T value)
        {
            SetValue(value, null, true);
        }

        public virtual void SetValue(T value, ValueExceptionBase valueException)
        {
            SetValue(value, valueException, IsExpected);
        }

        public virtual void SetValue(IDeviceField<T> valueInfo)
        {
            SetValue(valueInfo.Value, valueInfo.ValueException, true);
        }

        public virtual void SetValue(IDeviceField<T> vi, bool isExpected)
        {
            SetValue(vi.Value, vi.ValueException, vi.IsExpected);
        }

        public virtual void SetValue(T value, ValueExceptionBase valueException, bool isExpected)
        {
            ValueException = valueException;
            Value = value;
            IsExpected = isExpected;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //managed by derived classes
        }

        protected override sealed object OnGetValue()
        {
            return Value;
        }

        public override void Invalidate(ValueExceptionBase valueException)
        {
            Value = default(T);
            ValueException = valueException;
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //managed by derived classes
        }

        public sealed override void ReadFrom(DatagramStream src)
        {
            Value.ReadFrom(src);
        }

        public sealed override void WriteTo(DatagramStream dst)
        {
            Value.WriteTo(dst);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //managed by derived classes
            return null;
        }

        public new abstract T Value { get; protected set; }

        public override Type ValueType { get { return typeof(T); } }
    }
}