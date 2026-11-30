using RETIAMM.Common;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21
{
    public abstract class IEC21DeviceField : DeviceField
    {
        public IEC21DeviceField(int register, int registerCount, IDevice device, params ModelParam[] modelParams)
        : this(register, registerCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public IEC21DeviceField(int register, int registerCount, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
            Register = register;
            RegistersCount = registerCount;
            ValueException = new MissingValueException();
            Name = string.Format("{0}, Register:{1}, Count:{2}", GetType().Name.Replace("Attribute", string.Empty), Register, RegistersCount);
        }

        public int Register { get; protected set; }

        public int RegistersCount { get; protected set; }

        public virtual IEC21TypedValue TypedValue { get { throw new NotImplementedException(); } }

        public List<string> GetRegisters()
        {
            return Enumerable.Range(0, RegistersCount)
                             .Select(x => string.Format(CultureInfo.InvariantCulture, "{0}", Register + x))
                             .ToList();
        }

        public List<string> GetRegistersAsHex()
        {
            return Enumerable.Range(0, RegistersCount)
                             .Select(x => string.Format(CultureInfo.InvariantCulture, "{0:X}", Register + x))
                             .ToList();
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public abstract class IEC21DeviceField<T> : IEC21DeviceField, IDeviceField<T>
    {
        public IEC21DeviceField(int register, IDevice device, params ModelParam[] modelParams)
            : base(register, 1, device, modelParams)
        {
        }

        public IEC21DeviceField(int register, int registerCount, IDevice device, params ModelParam[] modelParams)
            : base(register, registerCount, device, modelParams)
        {
        }

        public IEC21DeviceField(int register, int registerCount, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
           : base(register, registerCount, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected object _acquiredValue;
        public sealed override void AcquireValue(object value)
        {
            try
            {
                ValueException = null;

                try
                {
                    if (value is string[])
                        OnAcquireValue((string[])value);
                    else
                        OnAcquireValue(new string[] { null });
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " Invalid Acquired value for " + this.ToString());
                    throw new CriticalValueException("Invalid Acquired value for " + this.ToString(), ex);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex, "Fail on Acquire:{0}", this.ToString());
                ValueException = new CriticalValueException(ex.Message, ex);
                //intentional not rethrown
            }
        }

        protected abstract void OnAcquireValue(string[] value);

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

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //managed by derived classes
            return null;
        }

        public new abstract T Value { get; protected set; }

        public override Type ValueType { get { return typeof(T); } }
    }
}
