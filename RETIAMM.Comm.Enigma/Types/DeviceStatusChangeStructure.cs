using RETIAMM.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Types
{
    public class DeviceStatusChangeStructure : IEnigmaStructure<DeviceStatusChangeStructure>
    {
        public byte NewStatus { get; set; }

        public void ReadFrom(DatagramStream src)
        {
            try
            {
                throw new NotImplementedException();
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
                dst.WriteByte(NewStatus);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(DeviceStatusChangeStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(DeviceStatusChangeStructure other, bool modifiedOnly)
        {
            if (!modifiedOnly || other.NewStatus != NewStatus)
                NewStatus = other.NewStatus;
        }

        public override string ToString()
        {
            try
            {
                return string.Format("NewStatus = {0}", NewStatus);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return base.ToString();
            }
        }
    }
}
