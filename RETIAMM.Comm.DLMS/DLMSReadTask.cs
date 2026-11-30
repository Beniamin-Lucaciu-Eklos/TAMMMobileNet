using RETIAMM.Comm.Dlms.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using TSM;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Dlms
{
    public class DLMSReadTask : TaskBase<DLMSFieldBase[]>
    {
        private TSM.DLMS.Connection _dlmsConnection;
        private DLMSFieldBase[] _attributes;

        public DLMSReadTask(TSM.DLMS.Connection dlmsConnection, DLMSFieldBase[] attributes)
        {
            _dlmsConnection = dlmsConnection;
            _attributes = attributes;
        }

        protected override void OnStartTask(IAsyncResult<DLMSFieldBase[]> asyncResult)
        {
            try
            {
                TSM.DLMS.Attribute[] tsmAttributes = _attributes.ToTSMAttributes();
                Dictionary<TSM.DLMS.Attribute, object> readTSMAttributes = _dlmsConnection.Get(tsmAttributes);

                foreach (KeyValuePair<TSM.DLMS.Attribute, object> kvp in readTSMAttributes)
                {
                    DLMSFieldBase attribute = _attributes.FindWith(kvp.Key);
                    if (kvp.Value is Exception)
                    {
                        TULogger.WriteError("Fail on read:{0} - value:{1}", attribute.ToString(), 
                                            kvp.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }
                    else
                    {
                        TULogger.WriteInfo("Read:{0} - value:{1}", attribute.ToString(), 
                                            kvp.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }

                    attribute.AcquireValue(kvp.Value);
                }

                asyncResult.SetAsCompleted(_attributes, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override DLMSFieldBase[] DefaultResult { get { return _attributes; } }
    }
}
