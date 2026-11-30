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
    public class PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_USN_SAMGAS_WITH_DIGICOM_FW };

        public PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrEmpty())
                {
                   


                    return TSM.DLMS.TypedValue.CreateStruct(
                                                        Value.Username.ToSamgasOctetString(),
                                                        Value.Password.ToSamgasOctetString()
                                                        );
                }
                else
                {
                    string nullString = null;
                    return TSM.DLMS.TypedValue.CreateStruct(
                                                         nullString.ToSamgasOctetString(),
                                                         nullString.ToSamgasOctetString()
                                                         );
                }
            }
        }
    }
}