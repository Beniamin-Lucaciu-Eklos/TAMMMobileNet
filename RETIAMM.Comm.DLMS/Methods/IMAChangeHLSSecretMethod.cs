using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using TSM;

namespace RETIAMM.Comm.Dlms.Methods
{
    public class IMAChangeHLSSecretMethod : DLMSMethod<byte[]>
    {
        public IMAChangeHLSSecretMethod(IDevice device)
            : base(new byte[] { 0, 0, 40, 0, 3, 255 }, 15, 2, device)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            if (value is byte[])
            {
                this.Value = (byte[])value;
            }
            else
            {
                throw new AuthenticationException();
            }
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return this.Value.ToOctetString(); } }

        public override bool IsValid { get { return this.ValueException == null && this.Value is byte[]; } }
    }
}
