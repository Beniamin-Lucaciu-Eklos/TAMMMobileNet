using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TSM;

namespace RETIAMM.Comm.Layers
{
    public class DemoWriterSerialLayer : SerialLayer
    {
        private string _xmlPathFileName;
        private DemoData _logData;

        public DemoWriterSerialLayer(ISerialPortInfo portInfo, PhysicalConnectionSettings physicalSettings, string xmlPathFileName)
            : base(portInfo, physicalSettings)
        {
            _xmlPathFileName = xmlPathFileName;
        }

        public override void Connect(ILayerSettings settings, ILowerLayer lowerLayer)
        {
            try
            {
                _logData = DemoData.Create(_xmlPathFileName);
            }
            catch
            {
                _logData = new DemoData(_xmlPathFileName);
            }

            base.Connect(settings, lowerLayer);
        }

        public override void Disconnect(ILayerSettings settings)
        {
            base.Disconnect(settings);

            if (_logData != null)
            {
                _logData.Write();
            }
        }

        public override int Send(TSM.Buffer buffer)
        {
            try
            {
                if (buffer == null)
                    throw new ArgumentNullException("TSM.Buffer");

                if (buffer.Length == 0)
                    throw new ArgumentException("TSM.Buffer");

                byte[] bytesToSend = new byte[buffer.Length];

                StringBuilder sbLog = new StringBuilder();

                int iByte = 0;
                for (int iBuffer = buffer.Start; iBuffer < buffer.End; ++iBuffer)
                {
                    bytesToSend[iByte++] = buffer[iBuffer];
                    sbLog.Append(buffer[iBuffer].ToString("x2"));
                }

                _logData.AppendRequest(sbLog.ToString());

                Write(bytesToSend, 0, bytesToSend.Length);
                buffer.Start += bytesToSend.Length;

                RETIAMMDebug.Log(DebugLogSources.DeviceIO, "Written on Serial port {0}", sbLog);

                return 0;
            }
            catch (Exception ex)
            {
                OnErrorReceived(this, new ErrorReceivedEventArgs(ex));
                return -1;
            }
        }

        protected override void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                StringBuilder sbLog = new StringBuilder();

                while (BytesToRead > 0 && _bufferStream.Length < _bufferStream.Size)
                {
                    byte b = (byte)ReadByte();
                    _bufferStream.Put(b);
                    sbLog.Append(b.ToString("x2"));
                }

                _logData.CurrentExchange.AppendResponse(sbLog.ToString());

                Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + "    " + string.Format("SerialPort_DataReceived - Upstream buffer start={0}, end={1}, length={2} - {3}", _bufferStream.Start, _bufferStream.End, _bufferStream.Length, sbLog));

                OnDataReceived(this, new DataEventArgs(_bufferStream));
            }
            catch (Exception ex)
            {
                Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + "    " + string.Format("SerialPort_DataReceived - Error: {0}", ex.Message));
            }
        }
    }
}
