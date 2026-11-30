using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TSM;

namespace RETIAMM.Common.Comm.Layers
{
    public class SerialLayer : SerialPort, IConnectableLowerLayer
    {
        public new event EventHandler<DataEventArgs> DataReceived;
        public new event EventHandler<ErrorReceivedEventArgs> ErrorReceived;

        private ISerialPortInfo _portInfo;
        protected TSM.Buffer _bufferStream;

        public SerialLayer(ISerialPortInfo portInfo, IPhysicalConnectionSettings physicalSettings)
            : this(portInfo, physicalSettings, 4096 + 1024)
        {
        }

        public SerialLayer(ISerialPortInfo portInfo, IPhysicalConnectionSettings physicalSettings, uint bufferSize)
            : this(portInfo, physicalSettings, Parity.None, 8, bufferSize)
        {
        }

        private SerialLayer(ISerialPortInfo portInfo, IPhysicalConnectionSettings physicalSettings, Parity parity, int dataBits, uint bufferSize)
            : base(portInfo.DeviceID, physicalSettings.GetBaudRate(), parity, dataBits, physicalSettings.GetStopBits())
        {
            _portInfo = portInfo;
            CreateBuffer(bufferSize);

            SetSignals(physicalSettings.GetHandshake());

            base.DataReceived += SerialPort_DataReceived;
        }

        public virtual void Connect(ILayerSettings settings, ILowerLayer lowerLayer)
        {
            RETIAMMDebug.Log(DebugLogSources.DeviceIO, "SerialLayer: Opening...");

            BaudRate = settings.PhysicalSettings.GetBaudRate();
            StopBits = settings.PhysicalSettings.GetStopBits();
            Handshake = settings.PhysicalSettings.GetHandshake();
            DataBits = settings.PhysicalSettings.GetDataBits();
            Parity = settings.PhysicalSettings.GetParity();

            OpenWithIOExceptionManagement();
        }

        public virtual void Disconnect(ILayerSettings settings)
        {
            if (IsOpen)
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceIO, "SerialLayer: Closing...");

                DiscardOutBuffer();
                DiscardInBuffer();
                Close();
            }
        }

        public virtual int Send(TSM.Buffer buffer)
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

                Write(bytesToSend, 0, bytesToSend.Length);
                buffer.Start += bytesToSend.Length;

                RETIAMMDebug.Log(DebugLogSources.DeviceIO, "SerialLayer: Written on Serial port {0} @ BaudRate: {1}", sbLog, BaudRate.ToString(CultureInfo.InvariantCulture));

                return 0;
            }
            catch (Exception ex)
            {
                OnErrorReceived(this, new ErrorReceivedEventArgs(ex));
                return -1;
            }
        }

        protected virtual void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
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

                RETIAMMDebug.Log(DebugLogSources.DeviceIO, "SerialLayer: DataReceived - Upstream buffer start={0}, end={1}, length={2} - {3}",
                                    _bufferStream.Start, _bufferStream.End, _bufferStream.Length, sbLog);

                OnDataReceived(this, new DataEventArgs(_bufferStream));
            }
            catch (Exception ex)
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceIO, "SerialLayer: DataReceived - Error: {0}", ex.Message);
            }
        }

        private void CreateBuffer(uint bufferSize)
        {
            if (_bufferStream != null)
                _bufferStream.Dispose();

            _bufferStream = new TSM.Buffer(bufferSize, 0, 0);
            _bufferStream.End = 0;
        }

        private void SetSignals(Handshake handshake)
        {
            RtsEnable = true;
            DtrEnable = true;
            Handshake = handshake;
        }

        protected virtual void OnDataReceived(object sender, DataEventArgs e)
        {
            var handler = DataReceived;
            if (handler != null)
            {
                handler(sender, e);
                e.Buf.Pack();
            }
        }

        protected virtual void OnErrorReceived(object sender, ErrorReceivedEventArgs e)
        {
            var handler = ErrorReceived;
            if (handler != null)
                handler(sender, e);
        }

        public bool IsConnected { get { return IsOpen; } }

        public void HandleBaudRateChangeOver(int baud)
        {
            RETIAMMDebug.Log(DebugLogSources.DeviceIO, "SerialLayer: HandleBaudRateChangeOver: Closing @ BaudRate: {0}...", BaudRate);

            Close();
            BaudRate = baud;
            Thread.Sleep(100);

            RETIAMMDebug.Log(DebugLogSources.DeviceIO, "SerialLayer: HandleBaudRateChangeOver: Opening @ BaudRate: {0}...", BaudRate);

            OpenWithIOExceptionManagement();
        }

        private void OpenWithIOExceptionManagement()
        {
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                if (_portInfo.IsBluetooth)
                    throw new BluetoothComPortIOException(ex, PortName);
                else
                    throw new DeviceComPortIOException(ex, PortName);
            }
        }
    }
}
