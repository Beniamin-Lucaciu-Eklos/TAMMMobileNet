using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Types
{
    public interface IEnigmaStructure : IReadable, IWriteable
    {
    }
    
    public interface IEnigmaStructure<T> : IEnigmaStructure where T : IReadable, IWriteable
    {
        void GetValuesFrom(T other);
        void GetValuesFrom(T other, bool modifiedOnly);
    }
}
