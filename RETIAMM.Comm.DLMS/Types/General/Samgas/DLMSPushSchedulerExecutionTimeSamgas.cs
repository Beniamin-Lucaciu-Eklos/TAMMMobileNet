using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;

namespace RETIAMM.Comm.Dlms.Types.General.Samgas
{
    public class DLMSPushSchedulerExecutionTimeSamgas : DLMSPushSchedulerExecutionTime
    {
        public DLMSPushSchedulerExecutionTimeSamgas() : base() { }

        public DLMSPushSchedulerExecutionTimeSamgas(PushSchedulerExecutionTime et) : base(et) { }
       
        public DLMSPushSchedulerExecutionTimeSamgas(byte[] date, byte[] time) : base (date, time) { }


        public TSM.DLMS.TypedValue GetFiorentiniFwTypedValue()
        {
            if(Value != null && Value.IsValid())
            {
                return base.GetTypedValue();
            }
            else
            {
                byte[] byDate = BuildNotSpecifiedDate();
                byte[] byTime = BuildNotSpecifiedTime();
                TSM.DLMS.TypedValue typedDate = byDate.ToOctetString();
                TSM.DLMS.TypedValue typedTime = byTime.ToOctetString();
                TSM.DLMS.TypedValue typedStructure = TSM.DLMS.TypedValue.CreateStruct(typedTime, typedDate);
                return typedStructure;
            }
        }

        private static byte[] BuildNotSpecifiedDate()
        {
            byte year_highbyte = NotSpecifiedValue;
            byte year_lowbyte = NotSpecifiedValue;
            byte month = NotSpecifiedValue;
            byte dayOfMonth = NotSpecifiedValue;
            byte dayOfWeek = NotSpecifiedValue;

            byte[] anyDate = new byte[] { year_highbyte, year_lowbyte, month, dayOfMonth, dayOfWeek };
            return anyDate;
        }

        private static byte[] BuildNotSpecifiedTime()
        {
            byte[] anyTime = new List<byte>() { NotSpecifiedValue, NotSpecifiedValue, NotSpecifiedValue, NotSpecifiedValue }.ToArray();
            return anyTime;
        }
    }
}
