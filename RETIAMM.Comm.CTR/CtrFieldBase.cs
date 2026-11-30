using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using System.Diagnostics;
using RETIAMM.Common;
using RETIAMM.Contracts;
using System.ComponentModel;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Comm.Ctr.Layers;

namespace RETIAMM.Comm.Ctr
{
    public enum CTRWriteModes
    {
        None,
        Register,
        ExecuteDirect,
        ExecuteByPreparing,
        UpdateFirmware
    }

    public abstract class CtrFieldBase : DeviceField
    {
        protected PacketsQueue _packetsForReading;

        public CtrFieldBase(CTRObj objID, IDevice device, params ModelParam[] modelParams)
        : this(objID, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public CtrFieldBase(CTRObj objID, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
            ObjID = objID;
            Name = string.Format("{0}, {1}={2}", GetType().Name.Replace("Attribute", string.Empty), ObjID, ((ushort)ObjID));
            ValueException = new MissingValueException();
            _packetsForReading = new PacketsQueue();
        }

        public CTRObj ObjID { get; private set; }

        public bool IsFirstItem { get; set; }

        public bool IsLastItem { get; set; }

        public CtrQueryStructureType QueryStructureType { get; private set; }

        public virtual GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            return null;
        }

        public virtual List<CTRPacket> RetrieveExecPacket()
        {
            return null;
        }

        public virtual BaseStrategy.Request FetchStrategyResult(StrategyResult sr)
        {
            throw new ApplicationException("ExecRequest base property called.");
        }

        public void InitializePacketsForReading()
        {
            _packetsForReading.Clear();
        }

        public virtual CTRPacket FetchNextPacketForReading()
        {
            if (!_packetsForReading.WasFilled)
                _packetsForReading.Enqueue(PacketBuilder.BuildGetRegisterPacket(Device.Model, ObjID));

            return _packetsForReading.DequeueOrNull();
        }

        public new virtual CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.None;
            }
        }

        protected static ClockValue SyncNow(int iTimeZone)
        {
            ClockValue result = new ClockValue();
            result.Gmt = (sbyte)iTimeZone;
            DateTime now = DateTime.Now;
            result.IsLegal = now.IsDaylightSavingTime();
            now = now.ToUniversalTime();
            int iOraLegale = (result.IsLegal) ? 1 : 0;
            result.When = now.AddHours(iTimeZone + iOraLegale);
            return result;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public abstract class CtrFieldBase<T> : CtrFieldBase, IDeviceField<T>
    {
        public CtrFieldBase(CTRObj objID, IDevice device, params ModelParam[] modelParams)
            : base(objID, device, modelParams)
        {
        }

        public CtrFieldBase(CTRObj objID, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(objID, device, microOpeParam, modelParams)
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
                    throw new CriticalValueException("Timeout", (TSMStabilizedException)value);
                }
                else if (value is TSMException)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, ((TSMException)value).Message));
                    throw new CriticalValueException(((TSMException)value).Message, (TSMException)value);
                }
                else if (value is Exception)
                {
                    Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire failed for {1}: {2}", DateTime.Now, this, ((Exception)value).Message));
                    throw new CriticalValueException(((Exception)value).Message, (Exception)value);
                }
                else
                {
                    this.ValueException = null;

                    try
                    {
                        OnAcquireValue(value);
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + " Invalid Acquired value for " + this.ToString());
                        throw new CriticalValueException("Invalid Acquired value for " + this.ToString(), ex);
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex, "Fail on Acquire:{0}", this.ToString());
                this.ValueException = new CriticalValueException(ex.Message, ex);
                //intentional not rethrown
            }
        }

        protected abstract void OnAcquireValue(object value);

        protected StrategyResult OnAcquireRegisterValue(List<CTRPacket> answers)
        {
            if (answers.Count() == 0)
                return null;
            CTRPacket answPack = answers[0];
            StrategyResult sr = PacketParser.ParseGetPacket(answPack, this.Device.Model);
            return sr;
        }

        protected StrategyResult OnAcquireTraceCValue(List<CTRPacket> answers)
        {
            if (answers.Count() == 0)
                return null;
            StrategyResult sr = PacketParser.ParseGetTraceCPacket(answers, this.Device.Model);
            return sr;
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
            this.ValueException = valueException;
            this.Value = value;
            this.IsExpected = isExpected;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //managed by derived classes
        }

        protected override sealed object OnGetValue()
        {
            return this.Value;
        }

        public override void Invalidate(ValueExceptionBase valueException)
        {
            this.Value = default(T);
            this.ValueException = valueException;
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