using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PPPAuthenticationForUniTSFiorentiniNBIoTAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_USN_PWD_NBIoT_WITH_FIORENTINI_FW };

        private const int OctetLength = 32;

        public PPPAuthenticationForUniTSFiorentiniNBIoTAttribute(IDevice device)
            : base(new byte[] { 0, 1, 25, 3, 0, 255 }, 44, 5, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSFiorentiniNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrEmpty())
                {
                   


                    return TSM.DLMS.TypedValue.CreateStruct(
                                                        Value.Username.ToSamgasOctetString(OctetLength),
                                                        Value.Password.ToSamgasOctetString(OctetLength)
                                                        );
                }
                else
                {
                    string nullString = null;
                    return TSM.DLMS.TypedValue.CreateStruct(
                                                         nullString.ToSamgasOctetString(OctetLength),
                                                         nullString.ToSamgasOctetString(OctetLength)
                                                         );
                }
            }
        }
    }
}