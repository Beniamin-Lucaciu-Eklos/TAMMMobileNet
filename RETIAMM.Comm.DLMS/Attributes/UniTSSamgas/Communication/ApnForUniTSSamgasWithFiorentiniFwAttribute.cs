using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class ApnForUniTSSamgasWithFiorentiniFwAttribute : ApnForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_SAMGAS_WITH_FIORENTINI_FW };

        private const int OctetLength = 64;

        public ApnForUniTSSamgasWithFiorentiniFwAttribute(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return Value.ToOctetString(OctetLength);
            }
        }
    }
}
