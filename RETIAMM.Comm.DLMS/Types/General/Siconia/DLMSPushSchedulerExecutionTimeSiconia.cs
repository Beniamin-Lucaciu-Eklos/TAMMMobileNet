using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;

namespace RETIAMM.Comm.Dlms.Types.General.Siconia
{
    public class DLMSPushSchedulerExecutionTimeSiconia : DLMSPushSchedulerExecutionTime
    {
        protected static readonly byte[] DateUnspecifiedNBIoT = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00 };
        protected static readonly byte[] TimeUnspecifiedNBIoT = new byte[] { 0x00, 0x00, 0x00, 0x00 };

        public DLMSPushSchedulerExecutionTimeSiconia() : base() { }

        public DLMSPushSchedulerExecutionTimeSiconia(PushSchedulerExecutionTime et) : base(et) { }
       
        public DLMSPushSchedulerExecutionTimeSiconia(byte[] date, byte[] time) : base (date, time) { }

        public static bool IsValidExecutionTimeForNBIoT(DLMSPushSchedulerExecutionTime value)
        {
            bool isValidForBaseCheck = value != null && value.IsValid && value.BytesDate != null &&
                value.BytesTime != null;

            if (!isValidForBaseCheck)
                return false;

            int i = 0;
            bool atLeastOneDifference = false;
            foreach (byte b in value.BytesDate)
            {
                if (b != DateUnspecifiedNBIoT[i])
                {
                    atLeastOneDifference = true;
                    break;
                }
                i += 1;
            }

            i = 0;
            if (!atLeastOneDifference)
            {
                foreach (byte b in value.BytesTime)
                {
                    if (b != TimeUnspecifiedNBIoT[i])
                    {
                        atLeastOneDifference = true;
                        break;
                    }
                    i += 1;
                }
            }

            return atLeastOneDifference;
        }

    }
}
