using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    public abstract class CtrGetRegisterDeviceField<T> : CtrFieldBase<T>
    {
        public CtrGetRegisterDeviceField(CTRObj objID, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(objID, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            throw new NotImplementedException();
        }

        public override T Value { get; protected set; }
    }
}
