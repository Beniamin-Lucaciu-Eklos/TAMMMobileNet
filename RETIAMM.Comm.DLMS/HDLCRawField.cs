using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using RETIAMM.Contracts.IValue;
using System.Diagnostics;
using TSM;
using RETIAMM.Common;

namespace RETIAMM.Comm.Dlms
{
    public class HDLCRawField : IDeviceField<byte[]>
    {
        public bool HasValueException { get { return this.ValueException != null; } }

        public bool IsExpected { get; set; }

        public bool IsValid { get; private set; }

        public bool IsValidAndExpected { get; private set; }

        public string Name { get; private set; }

        public void AcquireResponse(object value)
        {
            try
            {
                if (value is Exception)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw DLMSException.Create(((Exception)value).Message, (Exception)value);
                }
                else if (value is TSMStabilizedException)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed (Timeout) for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw DLMSException.Create("Timeout", (TSMStabilizedException)value);
                }
                else
                {
                    this.ValueException = null;

                    try
                    {
                        this.Response = (TSM.Buffer)value;
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " Invalid Acquired value for " + this.ToString());
                        throw DLMSValueParseException.Create(DLMSErrors.OtherError, this.ToString(), value, null, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex, "Fail on Acquire:{0}", this.ToString());
                this.ValueException = new CriticalValueException(ex);
                //intentional no rethrow
            }
        }

        public TSM.Buffer Response { get; private set; }

        public byte[] Value { get; private set; }

        public Type ValueType { get { return typeof(byte[]); } }

        public ValueExceptionBase ValueException { get; private set; }

        object IDeviceField.Value { get { return this.Value; } }

        public void SetValue(byte[] value)
        {
            SetValue(value, null, true);
        }

        public void SetValue(IDeviceField<byte[]> vi)
        {
            SetValue(vi.Value, vi.ValueException, vi.IsExpected);
        }

        public void SetValue(IDeviceField<byte[]> vi, bool isExpected)
        {
            SetValue(vi.Value, vi.ValueException, isExpected);
        }

        public void SetValue(byte[] value, ValueExceptionBase valueException)
        {
            SetValue(value, valueException, true);
        }

        public void SetValue(byte[] value, ValueExceptionBase valueException, bool isExpected)
        {
            this.Value = value;
            this.ValueException = valueException;
            this.IsExpected = isExpected;
            this.IsValid = valueException == null;
            this.IsValidAndExpected = isExpected & IsValid;
            this.Response = null;
        }

        public void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //nothing to do here
        }

        public void Reset()
        {
            this.Value = default(byte[]);
            this.ValueException = IValueConstants.DefaultException;
            this.IsExpected = true;
            this.IsValid = false;
            this.IsValidAndExpected = false;
            this.Name = null;
            this.Response = null;
        }

        public Exception AknowledgeReading(IDeviceValues valuesForReading, Exception operationException)
        {
            return null;
        }

        public Exception AcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting, Exception operationException)
        {
            return null;
        }

        public void Invalidate(ValueExceptionBase valueException)
        {
        }

        public IDevice Device
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public IEnumerable<ModelParam> ModelParams { get { return new List<ModelParam>(); } }

        public MicroOperationParam MicroOpeParam { get { return MicroOperationParam.Unassigned; } }

        public string DescriptiveValue
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string PreviousDescriptiveValue
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public DeviceFieldWriteMode WriteMode
        {
            get
            {
                throw new NotImplementedException();
            }
        }
    }
}