using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Enigma
{
    public class EnigmaReadTask : TaskBase<EnigmaFieldBase[]>
    {
        private EnigmaConnection _channel;
        private EnigmaFieldBase[] _attributes;

        public EnigmaReadTask(EnigmaConnection channel, EnigmaFieldBase[] attributes)
        {
            _channel = channel;
            _attributes = attributes;
        }

        protected override void OnStartTask(IAsyncResult<EnigmaFieldBase[]> asyncResult)
        {
            try
            {
                foreach (var attribute in _attributes)
                {
                    try
                    {
                        _channel.Read(attribute);
                        attribute.AcquireValue(null);

                        TULogger.WriteInfo("Read:{0} - value:{1}", attribute.ToString(), 
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }
                    catch (CriticalValueException ex)
                    {
                        TULogger.WriteError("Fail on reading:{0}", attribute.ToString());
                        attribute.Invalidate(ex);
                    }
                    catch (TSMStabilizedException ex)
                    {
                        TULogger.WriteError("Fail on reading:{0}", attribute.ToString());
                        attribute.Invalidate(new CriticalValueException(ClientResources.GetResourceString("OperationTimeout"), ex));
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError("Fail on reading:{0}", attribute.ToString());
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

        protected override EnigmaFieldBase[] DefaultResult { get { return _attributes; } }
    }
}