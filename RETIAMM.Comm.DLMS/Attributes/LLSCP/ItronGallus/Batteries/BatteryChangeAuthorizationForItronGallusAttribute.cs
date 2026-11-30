using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Batteries;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.Batteries
{
    public class BatteryChangeAuthorizationForItronGallusAttribute : BatteryChangeAuthorizationBaseAttribute
    {
        public BatteryChangeAuthorizationForItronGallusAttribute(IDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeAuthorizationForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override DLMS.TypedValue TypedValue
        {
            get
            {
                DLMS.TypedValue authorization = DLMS.TypedValue.CreateSimple(Value.AuthorizationFlags);
                DLMS.TypedValue presetDuration = DLMS.TypedValue.CreateSimple(Value.Duration);
                DLMS.TypedValue batteryChangeStructure = DLMS.TypedValue.CreateStruct(authorization, presetDuration);
                return batteryChangeStructure;
            }
        }
    }
}