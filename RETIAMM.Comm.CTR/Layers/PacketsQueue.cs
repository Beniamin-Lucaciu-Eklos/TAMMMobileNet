using RETIAMM.Comm.Ctr.HAL.Protocols;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Layers
{
    public class PacketsQueue : Queue<CTRPacket>
    {
        public new void Clear()
        {
            WasFilled = false;
            base.Clear();
        }

        public void EnqueueRange(IEnumerable<CTRPacket> items)
        {
            foreach (var item in items)
                Enqueue(item);
        }

        public new void Enqueue(CTRPacket item)
        {
            WasFilled = true;
            base.Enqueue(item);
        }

        public CTRPacket DequeueOrNull()
        {
            return Count > 0 ? Dequeue() : null;
        }

        public bool WasFilled { get; private set; }

        public bool Consumed { get { return WasFilled && Count == 0; } }
    }
}