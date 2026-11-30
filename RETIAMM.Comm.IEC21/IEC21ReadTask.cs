using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Common;
using RETIAMM.Contracts;
using System.Text.RegularExpressions;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21ReadTask : TaskBase<IEC21DeviceField[]>
    {
        private TSM.IEC21.Connection _iec21Connection;
        private IEC21DeviceField[] _attributes;

        public IEC21ReadTask(TSM.IEC21.Connection iec21Connection, IEC21DeviceField[] attributes)
        {
            _iec21Connection = iec21Connection;
            _attributes = attributes;
        }

        protected override void OnStartTask(IAsyncResult<IEC21DeviceField[]> asyncResult)
        {
            try
            {
                string valuePattern = @"^(\d+)\((.*?(?:\*(.*?))?)\)$";
                Regex regexValue = new Regex(valuePattern, RegexOptions.IgnoreCase);

                foreach (var attribute in _attributes)
                {
                    try
                    {
                        List<string> readValues = new List<string>();

                        foreach (string registry in attribute.GetRegisters())
                        {
                            string value = _iec21Connection.Read(registry);
                            Match m = regexValue.Match(value);
                            if (m.Success && m.Groups.Count == 4)
                            {
                                readValues.Add(m.Groups[2].Value);
                            }
                        }

                        attribute.AcquireValue(readValues.ToArray());
                        TULogger.WriteInfo("Read:{0} - value:{1}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }
                    catch (CriticalValueException ex)
                    {
                        TULogger.WriteError("Fail on read:{0}", attribute.ToString());
                        attribute.Invalidate(ex);
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError("Fail on read:{0}", attribute.ToString());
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