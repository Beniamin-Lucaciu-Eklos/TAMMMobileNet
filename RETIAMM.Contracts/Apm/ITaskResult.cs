using System;
namespace RETIAMM.Contracts.Apm
{
    public interface ITaskResult<T>
    {
        bool Canceled { get; }
        Exception Exception { get; }
        T Outcome { get; }
    }
}
