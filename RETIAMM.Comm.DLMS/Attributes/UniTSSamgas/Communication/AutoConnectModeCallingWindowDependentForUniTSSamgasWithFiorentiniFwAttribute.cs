using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute : AutoConnectModeCallingWindowDependentForUniTSSamgasBaseAttribute
    {
        protected new static readonly MicroOperationParam _SupportedMicroOpeParam = MicroOperationParam.WAKE_UP1;
        protected new static readonly ModelParam[] _SupportedModelParams = new ModelParam[] { ModelParam.ENABLE_SAC_COMMUNICATION_WINDOW_DEPENDENT_SAMGAS_WITH_FIORENTINI_FW };

        public AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute(IDevice device)
            : base(device, _SupportedMicroOpeParam, _SupportedModelParams)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute), _SupportedMicroOpeParam, _SupportedModelParams);
        }


    }
}