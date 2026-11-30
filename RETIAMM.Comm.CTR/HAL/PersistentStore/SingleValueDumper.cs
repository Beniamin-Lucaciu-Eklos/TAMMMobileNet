using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Ctr.HAL.PersistentStore
{
    public class SingleValueDumper
    {
        public OutType Grandezza { get; set; }
        public double? Valore { get; set; }
    }
}
