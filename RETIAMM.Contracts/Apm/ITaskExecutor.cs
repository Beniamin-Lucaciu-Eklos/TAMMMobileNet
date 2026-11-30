using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Apm
{
    public interface ITaskExecutor
    {
        ITaskResult<T> Execute<T>(DeviceCommContextHolder holder, string title, ITask<T> task);
        ITaskResult<T> Execute<T>(DeviceCommContextHolder holder, string title, ITask<T> task, int? overallTimeout);
    }
}
