using RETIAMM.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Apm
{
    public class TaskResult<T> : ITaskResult<T>
    {
        public TaskResult(T result, bool canceled, Exception ex)
        {
            this.Outcome = result;
            this.Canceled = canceled;
            this.Exception = ex;
        }

        public T Outcome { get; protected set; }
        public bool Canceled { get; protected set; }
        public Exception Exception { get; protected set; }
    }
}
