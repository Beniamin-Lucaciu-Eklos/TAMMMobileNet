using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Attributes;
using TSM;
using System.Threading;
using System.Diagnostics;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms
{
    public class DLMSWriteTask : TaskBase<DLMSFieldBase[]>
    {
        private TSM.DLMS.Connection _dlmsConnection;
        private DLMSFieldBase[] _attributes;

        public DLMSWriteTask(TSM.DLMS.Connection dlmsConnection, params DLMSFieldBase[] properties)
        {
            _dlmsConnection = dlmsConnection;
            _attributes = properties;
        }

        protected override void OnStartTask(IAsyncResult<DLMSFieldBase[]> asyncResult)
        {
            try
            {
                foreach (var attribute in _attributes)
                {
                    if (attribute.IsSkipWriting)
                    {
                        TULogger.WriteInfo("Writing skipped for {0} - value:{1}", attribute.ToString(), 
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                        continue;
                    }

                    if (attribute.WriteMode == DeviceFieldWriteMode.Program)
                    {
                        try
                        {
                            TSM.DLMS.AttributeAndValue aav = attribute.ToTSMAttributeAndValue();
                            KeyValuePair<TSM.DLMS.Attribute, Exception> writeResult = _dlmsConnection.Set(aav).First();
                            if (writeResult.Value != null)
                            {
                                attribute.AcquireValue(writeResult.Value);
                                TULogger.WriteError("Fail on write:{0} - value:{1}", attribute.ToString(), writeResult.Value.Message);
                            }
                            else
                            {
                                TULogger.WriteInfo("Successfully written:{0} - value:{1}", attribute.ToString(), 
                                                    attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                            }
                        }
                        catch (Exception ex)
                        {
                            attribute.AcquireValue(ex);
                            TULogger.WriteError("Unexpected error when writing:{0} - value:{1} - error{2}", attribute.ToString(), 
                                                attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        }
                    }
                    else if (attribute.WriteMode == DeviceFieldWriteMode.Exec)
                    {
                        try
                        {
                            KeyValuePair<TSM.DLMS.Attribute, object> execResult = _dlmsConnection.Exec(attribute.ToTSMAttributeAndValue()).First();
                            attribute.AcquireValue(execResult.Value);

                            if (attribute.ValueException == null)
                            {
                                TULogger.WriteInfo("Successfully executed:{0} ", attribute.ToString());
                            }
                            else
                                TULogger.WriteError("Fail on execute:{0} - {1}", attribute.ToString(), attribute.ValueException.Message);
                        }
                        catch (Exception ex)
                        {
                            TULogger.WriteError("Unexpected error when executing:{0} - {1}", attribute.ToString(), ex.Message);
                            attribute.AcquireValue(ex);
                        }
                    }
                    else
                    {
                        attribute.AcquireValue(new InvalidOperationException("Unknown Write mode"));
                    }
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
