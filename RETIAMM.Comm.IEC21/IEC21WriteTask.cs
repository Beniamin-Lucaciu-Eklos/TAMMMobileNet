using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Common.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Apm;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21WriteTask : TaskBase<IEC21DeviceField[]>
    {
        private TSM.IEC21.Connection _iec21Connection;
        private IEC21DeviceField[] _attributes;

        public IEC21WriteTask(TSM.IEC21.Connection iec21Connection, IEC21DeviceField[] attributes)
        {
            _iec21Connection = iec21Connection;
            _attributes = attributes;
        }

        protected override void OnStartTask(IAsyncResult<IEC21DeviceField[]> asyncResult)
        {
            try
            {
                foreach (var attribute in _attributes)
                {
                    try
                    {
                        IEC21TypedValue value = attribute.TypedValue;

                        for (int i = 0; i < value.Keys.Count; i++)
                        {
                            _iec21Connection.Write(value.Keys.ElementAt(i).ToString(), value.Values.ElementAt(i));
                        }

                        TULogger.WriteInfo("Successfully written:{0} - value:{1}", attribute.ToString(), 
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }
                    catch (CriticalValueException ex)
                    {
                        TULogger.WriteError("Fail on writing:{0} - value:{1} - error:{2}", attribute.ToString(), 
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        attribute.Invalidate(ex);
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError("Fail on writing:{0} - value:{1} - error:{2}", attribute.ToString(), 
                                                attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        attribute.Invalidate(new CriticalValueException(ex));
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

        protected override IEC21DeviceField[] DefaultResult { get { return _attributes; } }
    }
}