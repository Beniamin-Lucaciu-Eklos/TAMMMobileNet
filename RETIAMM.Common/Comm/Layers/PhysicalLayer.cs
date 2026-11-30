using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using TSM;
using System.Threading;
using RETIAMM.Contracts;

namespace RETIAMM.Common.Comm.Layers
{
    public class PhysicalLayer : IConnectableLowerLayer
    {
        public event EventHandler<DataEventArgs> DataReceived;
        public event EventHandler<ErrorReceivedEventArgs> ErrorReceived;

        private IConnectableLowerLayer _physicalConnection;
        private IPhysicalConnectionCreator _physicalConnectionCreator;

        private ILayerSettings _settingsForConnect;

        public PhysicalLayer(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            _physicalConnectionCreator = physicalConnectionCreator;
        }

        public void Connect(ILayerSettings settings, ILowerLayer lowerLayer)
        {
            if (!IsConnected)
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceIO, "PhysicalLayer: Connecting...");
                _settingsForConnect = settings;
                if (_physicalConnection == null)
                {
                    _physicalConnection = _physicalConnectionCreator.CreatePhysicalConnection(_settingsForConnect.PhysicalSettings);
                    _physicalConnection.DataReceived += OnDataReceived;
                    _physicalConnection.ErrorReceived += ErrorReceived;
                }
                _physicalConnection.Connect(_settingsForConnect, lowerLayer);
            }
        }

        public void Disconnect(ILayerSettings settings)
        {
            if (_physicalConnection != null && !settings.With(x => x.KeepPhysicalLayerOpened))
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceIO, "PhysicalLayer: Disconnecting...");

                try
                {
                    _physicalConnection.DataReceived -= OnDataReceived;
                    _physicalConnection.ErrorReceived -= ErrorReceived;
                    _physicalConnection.Disconnect(null);
                    _physicalConnection.Dispose();
                    _physicalConnection = null;
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally empty
                }
            }
        }

        public int Send(TSM.Buffer Buf)
        {
            if (_physicalConnection != null)
                return _physicalConnection.Send(Buf);
            else
                return -1;
        }

        protected virtual void OnDataReceived(object sender, DataEventArgs e)
        {
            try
            {
                var handler = DataReceived;
                if (e.Buf != null && e.Buf.Length > 0 && handler != null)
                    handler(sender, e);
            }
            catch
            {
                //intentionally empty
            }
        }

        protected virtual void OnErrorReceived(object sender, ErrorReceivedEventArgs e)
        {
            var handler = ErrorReceived;
            if (handler != null)
                handler(sender, e);
        }

        public bool CtsHolding
        {
            get
            {
                if (_settingsForConnect.With(x => x.PhysicalSettings).With(x => x.GetHandshake()) == Handshake.RequestToSend)
                {
                    if (RETIAMMDebug.DEBUG_COMM_DEMO)
                        return true;

                    SerialPort sp = _physicalConnection as SerialPort;
                    if (sp != null)
                    {
                        using (ManualResetEvent mre = new ManualResetEvent(false))
                        {
                            SerialPinChangedEventHandler ceh = (sender, e) =>
                            {
                                if (e.EventType == SerialPinChange.CtsChanged)
                                {
                                    if (sp.CtsHolding)
                                        mre.Set();
                                }
                            };
                            sp.PinChanged += ceh;
                            try
                            {
                                mre.WaitOne();
                            }
                            finally
                            {
                                sp.PinChanged -= ceh;
                            }
                            sp.Handshake = Handshake.RequestToSend;
                        }
                        return true;
                    }
                    else
                        return false;
                }
                else
                {
                    return _physicalConnection.With(x => x.CtsHolding);
                }
            }
        }

        public bool IsConnected { get { return _physicalConnection.With(x => x.IsConnected); } }

        public void Dispose()
        {
            Disconnect(null);
        }

        //void ILowerLayer.HandleBaudRateChangeOver(int baud)
        //{
        //    SerialPort sp = _physicalConnection as SerialPort;
        //    if (sp == null) return;
        //    sp.Close();
        //    sp.BaudRate = baud;
        //    Thread.Sleep(100);
        //    sp.Open();
        //}
    }
}
