using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Batteries;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Batteries
{
    public class BatteryChangeAuthorizationForUniTSAttribute : BatteryChangeAuthorizationBaseAttribute
    {
        public BatteryChangeAuthorizationForUniTSAttribute(IDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeAuthorizationForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override DLMS.TypedValue TypedValue
        {
            get
            {
                DLMS.TypedValue authorization = DLMS.TypedValue.CreateSimple(Value.AuthorizationFlags);

                byte durationForUNITS = Convert.ToByte(Value.Duration);
                DLMS.TypedValue presetDuration = DLMS.TypedValue.CreateSimple(durationForUNITS);

                DLMS.TypedValue batteryChangeStructure = DLMS.TypedValue.CreateStruct(authorization, presetDuration);
                return batteryChangeStructure;
            }
        }

        public override DLMSBatteryChangeAuthorization Value { get; protected set; }
    }
}