using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class PdrBaseAttribute : MeteringPointIDBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PDR;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PDR };
        public new int MaxLength = 14;

        public PdrBaseAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }        
    }
}