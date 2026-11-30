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
using RETIAMM.Comm.Dlms.Layers;

namespace RETIAMM.Comm.Dlms
{
    public class HDLCWriteTask : TaskBase<HDLCRawField[]>
    {
        private TSM.HDLC.Connection _hdlcConnection;
        private HDLCSettings _settings;
        private HDLCRawField[] _attributes;

        public HDLCWriteTask(TSM.HDLC.Connection hdlcConnection, HDLCSettings settings, params HDLCRawField[] attributes)
        {
            _hdlcConnection = hdlcConnection;
            _settings = settings;
            _attributes = attributes;
        }

        protected override void OnStartTask(IAsyncResult<HDLCRawField[]> asyncResult)
        {
            try
            {
                Exception encounteredException = null;
                foreach (var attribute in _attributes)
                {
                    if (encounteredException == null)
                    {
                        try
                        {
                            TSM.Buffer bufResponse = Send(attribute.Value);
                            attribute.AcquireResponse(bufResponse);
                        }
                        catch (Exception ex)
                        {
                            attribute.AcquireResponse(ex);
                            TULogger.WriteError("Unexpected error when writing:{0} - value:{1} - error{2}", attribute.ToString(), 
                                                attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                        }
                    }
                    else
                    {
                        attribute.AcquireResponse(encounteredException);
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

        private TSM.Buffer Send(byte[] packet)
        {
            TSM.Buffer bufResponse = null;

            using (ManualResetEvent mreDataReceived = new ManualResetEvent(false))
            {
                _hdlcConnection.DataReceived += (source, args) =>
                {
                    bufResponse = args.Buf;
                    mreDataReceived.Set();
                };

                TSM.Buffer buffer = new TSM.Buffer((uint)(packet.Length + 32), 16, 16);

                for (int i = 0; i < packet.Length; ++i)
                    buffer[buffer.Start + i] = packet[i];

                buffer.End = buffer.Start + packet.Length;

                int r = _hdlcConnection.Send(buffer);
                if (r != 0)
                    throw new TSM.TSMException((uint)r);

                if (!mreDataReceived.WaitOne((int)((_settings.ConnectionRetries + 2) * _settings.Timeout)))
                    throw new TSM.TSMStabilizedException();
            }

            return bufResponse;
        }

        protected override HDLCRawField[] DefaultResult { get { return _attributes; } }
    }
}