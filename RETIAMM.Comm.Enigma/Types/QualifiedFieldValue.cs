using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Types
{
    public abstract class QualifiedFieldValue<T> : IReadable, IWriteable, IEquatable<T>
    {
        public QualifiedFieldValue(DatagramStream src, int rawSize)
        {
            RawSize = rawSize;
            ReadFrom(src);
        }

        public int RawSize { get; private set; }

        public byte[] RawValue { get; set; }

        public void ReadFrom(DatagramStream src)
        {
            long position = src.Position;

            RawValue = src.ReadBytes(RawSize);

            src.Seek(position, SeekOrigin.Begin);
            ReadInnerValues(src);
        }

        protected abstract void ReadInnerValues(DatagramStream src);

        protected abstract void WriteInnerValues(DatagramStream dst);

        public void WriteTo(DatagramStream dst)
        {
            WriteInnerValues(dst);
        }

        public abstract bool Equals(T other);
    }
}
