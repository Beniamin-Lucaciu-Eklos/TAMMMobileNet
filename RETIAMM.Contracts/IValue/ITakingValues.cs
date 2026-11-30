using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.IValue
{
    public interface ITakingValues<T>
    {
        T GetValuesFrom(T other);
    }
}
