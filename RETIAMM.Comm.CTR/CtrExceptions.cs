using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    [Serializable]
    public class CtrBeforeConversationException : ValueExceptionBase
    {
        public CtrBeforeConversationException() : base() { }

        public CtrBeforeConversationException(string message) : base(message) { }

        public CtrBeforeConversationException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected CtrBeforeConversationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class CtrUpgradeFirmwareException : ValueExceptionBase
    {
        public CtrUpgradeFirmwareException () : base() { }

        public CtrUpgradeFirmwareException (string message) : base(message) { }
        
        public CtrUpgradeFirmwareException (string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected CtrUpgradeFirmwareException (SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
