using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PdrForUniTSAttribute : PdrBaseAttribute
    {
        public PdrForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 1, 10, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PdrForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override DLMS.TypedValue TypedValue
        {
            get
            {
                return Value.ToVisibleString();
            }
        }
    }
}