using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    public static class CtrExtensions
    {
        public static CtrFieldBase[] ConvertToCtrProperty(this IValueInfo[] values)
        {
            CtrFieldBase[] dlmsProperties = values.Select(x => (CtrFieldBase)x).ToArray();
            return dlmsProperties;
        }

        public static IValueInfo[] ConvertToValueInfo(this CtrFieldBase[] values)
        {
            IValueInfo[] valueInfos = values.Select(x => (IValueInfo)x).ToArray();
            return valueInfos;
        }

        public static TaskResult<IValueInfo[]> ConvertToValueInfo(this ITaskResult<CtrFieldBase[]> value)
        {
            return new TaskResult<IValueInfo[]>(value.Outcome.ConvertToValueInfo(), value.Canceled, value.Exception);
        }
    }
}
