using RETIAMM.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Types
{
    public class PostCardSMSStructure : IEnigmaStructure<PostCardSMSStructure>
    {
        public byte PostCardReason { get; set; }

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
                dst.WriteByte(PostCardReason);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(PostCardSMSStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(PostCardSMSStructure other, bool modifiedOnly)
        {
            if (!modifiedOnly || other.PostCardReason != PostCardReason)
                PostCardReason = other.PostCardReason;
        }

        public override string ToString()
        {
            try
            {
                return string.Format("PostCardReason = {0}", PostCardReason);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return base.ToString();
            }
        }
    }
}
