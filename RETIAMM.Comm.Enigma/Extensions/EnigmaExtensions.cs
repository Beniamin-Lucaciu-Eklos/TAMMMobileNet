using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;
using TSM.Enigma.DataType;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Enigma.Types;

namespace RETIAMM.Comm.Enigma.Extensions
{
    public static class EnigmaExtensions
    {
        public static bool IsValueTouched<T>(this QualifiedFieldRaw<T> field)
        {
            return field.Q != 0;
        }

        public static void TouchValue(this QualifiedByteArray field)
        {
            field.Q = FieldQualifier.Update;
        }

        public static void TouchValue(this QualifiedField<ModemPowerOnStrategyAtEndOfMetrologicalDay> field)
        {
            field.Q = FieldQualifier.Update;
        }
        
        public static void GetValuesFrom(this QualifiedString dst, QualifiedString src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value;
        }

        public static void GetValuesFrom(this QualifiedByte dst, QualifiedByte src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value;
        }

        public static void GetValuesFrom(this QualifiedByteArray dst, QualifiedByteArray src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value != null ? new List<byte>(src.Value).ToArray() : new byte[] { };
        }

        public static void GetValuesFrom(this QualifiedU24 dst, QualifiedU24 src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value;
        }

        public static void GetValuesFrom(this QualifiedUInt dst, QualifiedUInt src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value;
        }

        public static void GetValuesFrom(this QualifiedULong dst, QualifiedULong src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value;
        }

        public static void GetValuesFrom(this QualifiedUShort dst, QualifiedUShort src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value;
        }

        public static void GetValuesFrom(this QualifiedField<GEOCoord> dst, QualifiedField<GEOCoord> src, bool modifiedOnly)
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = new GEOCoord(src.Value.Latitude, src.Value.Longitude);
        }

        public static void GetValuesFrom<T>(this QualifiedField<T> dst, QualifiedField<T> src, bool modifiedOnly) where T : IEquatable<T>
        {
            if (!modifiedOnly || src.Q == FieldQualifier.Update)
                dst.Value = src.Value;
        }
    }
}