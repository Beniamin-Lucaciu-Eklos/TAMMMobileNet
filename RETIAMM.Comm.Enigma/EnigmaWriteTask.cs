using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Contracts.Devices;
using TSM;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Enigma
{
    public class EnigmaWriteTask : TaskBase<EnigmaFieldBase[]>
    {
        private EnigmaConnection _channel;
        private EnigmaFieldBase[] _attributes;

        public EnigmaWriteTask(EnigmaConnection channel, params EnigmaFieldBase[] attributes)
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
                        if (attribute.WriteMode == DeviceFieldWriteMode.Program)
                            _channel.Write(attribute);
                        else if (attribute.WriteMode == DeviceFieldWriteMode.Exec)
                            _channel.Exec(attribute);
                        else if (attribute.WriteMode == DeviceFieldWriteMode.UploadFirmware)
                            _channel.UploadFirmware(attribute);
                        else
                            throw new InvalidOperationException(string.Format("Unknown Write mode: {0}", attribute.WriteMode));

                        attribute.AcquireValue(null);

                        TULogger.WriteInfo("Successfully written:{0} - value:{1}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)));
                    }
                    catch (CriticalValueException ex)
                    {
                        TULogger.WriteError("Fail on writing:{0} - value:{1} - error:{2}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        attribute.Invalidate(ex);
                    }
                    catch (TSMStabilizedException ex)
                    {
                        TULogger.WriteError("Fail on writing:{0} - value:{1} - error:{2}", attribute.ToString(),
                                            attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        attribute.Invalidate(new CriticalValueException(ClientResources.GetResourceString("OperationTimeout"), ex));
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

        protected override EnigmaFieldBase[] DefaultResult { get { return _attributes; } }
    }
}
