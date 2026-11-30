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
    public abstract class GlobalScriptMethod : DLMSMethod<ushort>
    {
        protected abstract ushort ScriptID { get;  }

        public GlobalScriptMethod(IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple(Value); } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ScriptID);
        }
    }
}
