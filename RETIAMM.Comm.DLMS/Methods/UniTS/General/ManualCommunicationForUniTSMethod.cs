using RETIAMM.Comm.Dlms.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Methods;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.General
{
    public class ManualCommunicationForUniTSMethod : GlobalScriptMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MANUAL_COMMUNICATION };


        public ManualCommunicationForUniTSMethod(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ManualCommunicationForUniTSMethod(IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ManualCommunicationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ushort ScriptID { get { return 21; } } //protected override ushort ScriptID => 21;
    }
}
