using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace RETIAMM.BL.WorkOrder
{
    public enum WorkOrderErrorCodes
    {
        None,
        Others,
        NoWorkOrderToImport,
        NoActivitiesToImport,
    }

    [Serializable]
    internal class WorkOrderException : Exception
    {
        public WorkOrderException() : base() { }

        public WorkOrderException(string message) : base(message) { }

        public WorkOrderException(string message, Exception innerException) : base(message, innerException) { }

        public WorkOrderException(WorkOrderErrorCodes errorCode, string message)
            : this(errorCode, message, null)
        {
        }

        public WorkOrderException(WorkOrderErrorCodes errorCode, string message, Exception innerException)
            : this(message, innerException)
        {
            this.ErrorCode = errorCode;
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected WorkOrderException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            this.ErrorCode = (WorkOrderErrorCodes)info.GetInt32("ErrorCode");
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("ErrorCode", (int)this.ErrorCode);
            base.GetObjectData(info, context);
        }

        public WorkOrderErrorCodes ErrorCode { get; protected set; }
    }
}
