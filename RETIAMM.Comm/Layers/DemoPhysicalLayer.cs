using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using System.Xml.Serialization;
using System.IO;
using System.Threading;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Layers
{
    public class DemoDataExchange
    {
        public DemoDataExchange()
            : this(string.Empty, string.Empty)
        {

        }

        public DemoDataExchange(string request)
            : this(request, string.Empty)
        {
        }

        public DemoDataExchange(string request, string response)
        {
            this.Request = request;
            this.Response = response;
        }

        public string Request { get; set; }
        public string Response { get; set; }

        public void AppendResponse(string response)
        {
            this.Response += response;
        }
    }

    [XmlRoot("DemoData", Namespace = "http://terranovasoftware.eu/RETIAMM/DemoData")]
    public class DemoData : List<DemoDataExchange>
    {
        protected DemoData()
        {
        }

        public DemoData(string xmlPathFileName)
        {
            this.XmlPathFileName = xmlPathFileName;
        }

        public string XmlPathFileName { get; set; }

        public DemoDataExchange CurrentExchange { get; protected set; }

        public void AppendRequest(string request)
        {
            CurrentExchange = new DemoDataExchange(request);
            this.Add(CurrentExchange);
        }

        public static DemoData Create(string xmlPathFileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(DemoData));
            using (TextReader textReader = new StreamReader(xmlPathFileName))
            {
                DemoData demoData = (DemoData)serializer.Deserialize(textReader);
                demoData.XmlPathFileName = xmlPathFileName;
                return demoData;
            }
        }

        public void Write()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(DemoData));
            using (TextWriter textWriter = new StreamWriter(this.XmlPathFileName))
            {
                serializer.Serialize(textWriter, this);
            }
        }
    }

    public class DemoPhysicalLayer : IConnectableLowerLayer
    {
        public event EventHandler<DataEventArgs> DataReceived;
        public event EventHandler<ErrorReceivedEventArgs> ErrorReceived;

        private TSM.Buffer _bufferStream;
        private List<DemoDataExchange> _sampleData;

        public DemoPhysicalLayer(List<DemoDataExchange> sampleData)
            : this(sampleData, 4096 + 32)
        {
        }

        public DemoPhysicalLayer(List<DemoDataExchange> sampleData, uint bufferSize)
        {
            CreateBuffer(bufferSize);
            _sampleData = sampleData;
        }

        public void Connect(ILayerSettings settings, ILowerLayer lowerLayer)
        {
            IsConnected = true;
        }

        public void Disconnect(ILayerSettings settings)
        {
            IsConnected = false;
        }

        public int Send(TSM.Buffer buffer)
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

                //Write(bytesToSend, 0, bytesToSend.Length);
                buffer.Start += bytesToSend.Length;

                Trace.WriteLine("Wrote on Serial port " + sbLog.ToString());

                DemoDataExchange foundItem = _sampleData.FirstOrDefault(x => x.Request.Equals(sbLog.ToString(), StringComparison.OrdinalIgnoreCase));

                if (foundItem != null)
                {
                    byte[] responseBytes = foundItem.Response.HexStringToByteArray();

                    for (int i = 0; i < responseBytes.Length; i++)
                    {
                        if (_bufferStream.Length >= _bufferStream.Size)
                            break;
                        _bufferStream.Put(responseBytes[i]);
                        sbLog.Append(responseBytes[i].ToString("x2"));
                    }

                    Trace.WriteLine(DateTime.Now.ToString("yyyyMMdd hh:mm:ss") + "    " + string.Format("SerialPort_DataReceived - Upstream buffer start={0}, end={1}, length={2} - {3}", _bufferStream.Start, _bufferStream.End, _bufferStream.Length, sbLog));

                    Thread.CurrentThread.CreateLocalizedBackgroundThread(() =>
                    {
                        try
                        {
                            OnDataReceived(this, new DataEventArgs(_bufferStream));
                        }
                        catch (Exception ex)
                        {
                            OnErrorReceived(this, new ErrorReceivedEventArgs(ex));
                        }
                    }, ToString()).Start();
                }

                return 0;
            }
            catch (Exception ex)
            {
                OnErrorReceived(this, new ErrorReceivedEventArgs(ex));
                return -1;
            }
        }

        public bool CtsHolding { get { return true; } }

        public bool IsConnected { get; private set; }

        private void CreateBuffer(uint bufferSize)
        {
            if (_bufferStream != null)
                _bufferStream.Dispose();

            _bufferStream = new TSM.Buffer(bufferSize, 0, 0);
            _bufferStream.End = 0;
        }

        protected virtual void OnDataReceived(object sender, DataEventArgs e)
        {
            var handler = DataReceived;
            if (handler != null)
                handler(sender, e);
        }

        protected virtual void OnErrorReceived(object sender, ErrorReceivedEventArgs e)
        {
            var handler = ErrorReceived;
            if (handler != null)
                handler(sender, e);
        }

        public void Dispose()
        {
            //nothing to do
        }

        public void HandleBaudRateChangeOver(int baud)
        {
            //nothing to do
        }
    }
}
