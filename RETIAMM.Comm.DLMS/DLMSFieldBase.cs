using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using System.Diagnostics;
using RETIAMM.Common;
using RETIAMM.Contracts;
using System.ComponentModel;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms
{
    public enum DLMSReadMode
    {
        None,
        Value,
        Selector
    }

    public abstract class DLMSFieldBase : DeviceField
    {
        public DLMSFieldBase(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
            TSMAttribute = OnAttributeCreation(obis, classID, id);
            ValueException = new MissingValueException();
            string formattedObis = string.Format(CultureInfo.InvariantCulture, "{0}-{1}:{2}.{3}.{4}.{5}",
                                                    TSMAttribute.Obis[0], TSMAttribute.Obis[1], TSMAttribute.Obis[2], TSMAttribute.Obis[3], TSMAttribute.Obis[4], TSMAttribute.Obis[5]);
            Name = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3}", GetType().Name.Replace("Attribute", string.Empty), formattedObis, TSMAttribute.ClassId, TSMAttribute.Id);
        }

        public TSM.DLMS.Attribute TSMAttribute { get; private set; }

        protected virtual DLMS.Attribute OnAttributeCreation(byte[] obis, int classID, int id)
        {
            if (ReadMode == DLMSReadMode.Selector)
            {
                throw new InvalidOperationException();
            }
            else
            {
                return new TSM.DLMS.Attribute(obis, classID, id);
            }
        }

        public virtual TSM.DLMS.TypedValue TypedValue { get { throw new NotImplementedException(); } }

        public abstract bool CanRead { get; }

        public abstract DLMSReadMode ReadMode { get; }

        public override string ToString()
        {
            return Name;
        }
    }

    public abstract class DLMSFieldBase<T> : DLMSFieldBase, IDeviceField<T>
    {
        public DLMSFieldBase(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        protected object _acquiredValue;
        public sealed override void AcquireValue(object value)
        {
            try
            {
                _acquiredValue = value;
                if (value is TSMStabilizedException)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed (Timeout) for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw DLMSException.Create("Timeout", (TSMStabilizedException)value);
                }
                else if (value is TSMException)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, ((TSMException)value).Message));
                    if (((TSMException)value).Result == (uint)TSM.Result.TemporaryFail)
                        throw new DLMSTemporaryException(((TSMException)value).Message);
                    else
                        throw DLMSException.Create(((TSMException)value).Message, (TSMException)value);
                }
                else if (value is Exception)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw DLMSException.Create(((Exception)value).Message, (Exception)value);
                }
                else
                {
                    ValueException = null;

                    try
                    {
                        OnAcquireValue(value);
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " Invalid Acquired value for " + ToString());
                        throw DLMSValueParseException.Create(DLMSErrors.OtherError, ToString(), value, typeof(T), ex);
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex, "Fail on Acquire:{0}", ToString());
                ValueException = new CriticalValueException(ex);
                //intentional no rethrow
            }
        }

        protected abstract void OnAcquireValue(object value);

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