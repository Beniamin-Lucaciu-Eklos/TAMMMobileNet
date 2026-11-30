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
    public class ValveDisconnectControlSingleActionScheduleExecutedScriptForItronGallusMethod : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_REMOTE_DISCONNECT };

        private static readonly ushort CloseValveScriptID = 3;
        private static readonly ushort OpenValveScriptID = 2;
        private static readonly byte[] Obis = new byte[] { 0, 0, 10, 0, 106, 255 };

        public ValveDisconnectControlSingleActionScheduleExecutedScriptForItronGallusMethod(IDevice device)
            : base(new byte[] { 0, 0, 15, 0, 1, 255 }, 22, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutedScriptForItronGallusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return DLMS.TypedValue.CreateStruct(

                                                     DLMS.TypedValue.CreateOctectString(Obis),
                                                     DLMS.TypedValue.CreateSimple(Value)
                                                     );
            }
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ValveOutputState.Value ? OpenValveScriptID : CloseValveScriptID);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }
    }
}
