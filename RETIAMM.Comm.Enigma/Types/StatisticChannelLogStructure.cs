using RETIAMM.Comm.Enigma.Extensions;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;
using TSM.Enigma.DataType;

namespace RETIAMM.Comm.Enigma.Types
{
    public class StatisticChannelLogStructure : IEnigmaStructure<StatisticChannelLogStructure>
    {
        public readonly QualifiedByteArray QChannelConfiguration = new QualifiedByteArray(15);

        public byte Enabled { get; private set; }

        public uint ActivationDateTime { get; private set; }

        public uint ReActivationHours { get; private set; }

        public ushort SamplingMinutes { get; private set; }

        public uint EndRegistration { get; private set; }

        public void Disable()
        {
            Enabled = 0;
            ActivationDateTime = 0xFFFFFFFF;
            ReActivationHours = 0xFFFFFFFF;
            SamplingMinutes = 0;
            EndRegistration = 0;

            QChannelConfiguration.Value = SimpleValues2Bytes();
        }

        public void Enable()
        {
            Enabled = 1;
            ActivationDateTime = System.DateTime.Now.ToUnixSeconds();
            ReActivationHours = 0xFFFFFF;
            SamplingMinutes = 1;
            EndRegistration = 0xFFFFFFFF;

            QChannelConfiguration.Value = SimpleValues2Bytes();
        }

        public void GetValuesFrom(StatisticChannelLogStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(StatisticChannelLogStructure other, bool modifiedOnly)
        {
            QChannelConfiguration.GetValuesFrom(other.QChannelConfiguration, modifiedOnly);
            Bytes2SimpleValues(QChannelConfiguration.Value);
        }

        public void ReadFrom(DatagramStream src)
        {
            try
            {
                QChannelConfiguration.ReadFrom(src);
                Bytes2SimpleValues(QChannelConfiguration.Value);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void WriteTo(DatagramStream dst)
        {
            try
            {
                QChannelConfiguration.Value = SimpleValues2Bytes();
                QChannelConfiguration.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        private void Bytes2SimpleValues(byte[] bytes)
        {
            using (DatagramStream ds = new DatagramStream(bytes))
            {
                Enabled = (byte)ds.ReadByte();
                ActivationDateTime = ds.ReadBEUInt();
                ReActivationHours = ds.ReadBEUInt();
                SamplingMinutes = ds.ReadBEUShort();
                EndRegistration = ds.ReadBEUInt();
            }
        }

        private byte[] SimpleValues2Bytes()
        {
            using (DatagramStream ds = new DatagramStream())
            {
                ds.WriteByte(Enabled);
                ds.WriteBEUInt(ActivationDateTime);
                ds.WriteBEUInt(ReActivationHours);
                ds.WriteBEUShort(SamplingMinutes);
                ds.WriteBEUInt(EndRegistration);
                return ds.ToArray();
            }
        }

        public override string ToString()
        {
            try
            {
                return string.Format("QChannelConfiguration = {0}, Enabled = {1}, ActivationDateTime = {2}, ReActivationHours = {3},"
                                    + " SamplingMinutes = {4}, EndRegistration = {5}",
                                      QChannelConfiguration.Value.ValueToString(),
                                      Enabled.ValueToString(),
                                      ActivationDateTime.ValueToString(),
                                      ReActivationHours.ValueToString(),
                                      SamplingMinutes.ValueToString(),
                                      EndRegistration.ValueToString());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return base.ToString();
            }
        }
    }
}