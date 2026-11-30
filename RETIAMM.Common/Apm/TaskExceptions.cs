using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Common.Apm
{
    [Serializable]
    public class TaskExecutionCanceledException : OperationCanceledException
    {
        private const string DefaultMessageKey = "OperationCanceled";

        public TaskExecutionCanceledException()
            : base(ClientResources.GetResourceString(DefaultMessageKey))
        {
        }

        public TaskExecutionCanceledException(CancellationToken token)
            : base(ClientResources.GetResourceString(DefaultMessageKey), token)
        {
        }

        protected TaskExecutionCanceledException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class TaskCanceledException : TaskExecutionCanceledException
    {
        public TaskCanceledException()
        {
        }

        public TaskCanceledException(CancellationToken token)
            : base(token)
        {
        }

        protected TaskCanceledException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}