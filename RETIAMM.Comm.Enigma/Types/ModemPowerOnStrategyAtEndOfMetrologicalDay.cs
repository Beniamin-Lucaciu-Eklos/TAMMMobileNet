using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Types
{
    public class ModemPowerOnStrategyAtEndOfMetrologicalDay : QualifiedFieldValue<ModemPowerOnStrategyAtEndOfMetrologicalDay>
    {
        public const int UntouchableBytesSize = 9;

        public ModemPowerOnStrategyAtEndOfMetrologicalDay(DatagramStream src)
            : base(src, 12)
        {
        }

        protected override void ReadInnerValues(DatagramStream src)
        {
            PowerOnEnablingAtEndOfMetrologicalDay = Convert.ToByte(src.ReadByte());

            ushort wakeUpMinutes = src.ReadBEUShort();
            WakeUpMinutes = TimeSpan.FromMinutes(wakeUpMinutes);

            Untouchable = src.ReadBytes(UntouchableBytesSize);
        }

        protected override void WriteInnerValues(DatagramStream dst)
        {
            dst.WriteByte(PowerOnEnablingAtEndOfMetrologicalDay);
            dst.WriteBEUShort(Convert.ToUInt16(WakeUpMinutes.TotalMinutes));
            dst.WriteBytes(Untouchable, UntouchableBytesSize);
        }

        public override bool Equals(ModemPowerOnStrategyAtEndOfMetrologicalDay other)
        {
            return PowerOnEnablingAtEndOfMetrologicalDay == other.PowerOnEnablingAtEndOfMetrologicalDay
                    && WakeUpMinutes == other.WakeUpMinutes
                    && Untouchable.SequenceEqual(other.Untouchable);
        }

        public byte PowerOnEnablingAtEndOfMetrologicalDay { get; set; }

        public TimeSpan WakeUpMinutes { get; set; }

        public byte[] Untouchable { get; private set; }

        public override string ToString()
        {
            try
            {
                return string.Format("PowerOnEnablingAtEndOfMetrologicalDay = {0}, WakeUpMinutes = {1}, Untouchable = {2}",
                                        PowerOnEnablingAtEndOfMetrologicalDay.ValueToString(),
                                        WakeUpMinutes.ValueToString(),
                                        Untouchable.ValueToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return base.ToString();
            }
        }
    }
}