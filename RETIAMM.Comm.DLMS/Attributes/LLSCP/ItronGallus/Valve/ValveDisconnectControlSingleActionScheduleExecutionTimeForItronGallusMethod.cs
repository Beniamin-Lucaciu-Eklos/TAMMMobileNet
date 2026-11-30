using RETIAMM.Comm.Dlms.Attributes;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutionTimeForItronGallusMethod : DLMSAttribute<DateTime>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_REMOTE_DISCONNECT };

        private static readonly DateTime ExecutionTime = new DateTime(2000, 1, 1, 0, 0, 1);

        public ValveDisconnectControlSingleActionScheduleExecutionTimeForItronGallusMethod(IDevice device)
            : base(new byte[] { 0, 0, 15, 0, 1, 255 }, 22, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutionTimeForItronGallusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return DLMS.TypedValue.CreateArray(
                    DLMS.TypedValue.CreateStruct(
                        DLMS.TypedValue.CreateOctectString(new byte[] { 0, 0, 0, 0 }), //00:00
                        DLMS.TypedValue.CreateOctectString(new byte[] { 0x07, 0xD0, 0x1, 0x1, 0xFF}))); //2000-01-01
            }
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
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

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new DateTime(2000,1,1,0,0,0));
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }

        public override DateTime Value { get; protected set; }
    }
}
