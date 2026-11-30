using RETIAMM.Common;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Valve
{
    public abstract class ValveDisconnectControlSingleActionScheduleExecutionTimeBaseAttribute : DLMSAttribute<DateTime>
    {
        protected ValveDisconnectControlSingleActionScheduleExecutionTimeBaseAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(new byte[] { 0, 0, 15, 0, 1, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        protected abstract byte[] DefaultTime { get; }

        protected abstract byte[] DefaultDate { get; }

        protected abstract int DefaultYear { get; }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                byte[] baDate = new byte[DefaultDate.Length];
                Array.Copy(DefaultDate, baDate, DefaultDate.Length);

                try
                {
                    var baValue = new DLMS.Date(Value).ToByteArray();
                    baDate[0] = baValue[0];
                    baDate[1] = baValue[1];
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    Array.Copy(DefaultDate, baDate, DefaultDate.Length);
                }

                return DLMS.TypedValue.CreateArray(
                    DLMS.TypedValue.CreateStruct(
                        DLMS.TypedValue.CreateOctectString(DefaultTime),
                        DLMS.TypedValue.CreateOctectString(baDate)));
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            int deviceYear = valuesForReading.LocalTime.Value != DateTime.MinValue
                                        ? valuesForReading.LocalTime.Value.Year
                                        : DefaultYear;
            SetValue(new DateTime(deviceYear, 1, 1, 0, 0, 1));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.ValveOutputState.Value)
            {
                valuesForReading.ValveControlState.SetValue(ValveControlStateValues.ReadyForReconnection);
            }
            else
            {
                valuesForReading.ValveOutputState.SetValue(false);
                valuesForReading.ValveControlState.SetValue(ValveControlStateValues.Disconnected);
            }

        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }

        public override DateTime Value { get; protected set; }
    }
}
