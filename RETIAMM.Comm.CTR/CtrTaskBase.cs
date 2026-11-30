using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using TSM;

namespace RETIAMM.Comm.Ctr
{
    public abstract class CtrTaskBase : TaskBase<CtrFieldBase[]>
    {
        protected PhysicalLayer _physicalLayer;
        protected CtrFieldBase[] _attributes;
        protected CtrSettings _settings;
        protected IDevice _device;
        protected IDeviceModel _model;

        protected ManualResetEvent _mreHandshaked;
        private byte[] _dataToSend;
        protected int _receivedBytes;
        protected byte[] _receivedBuffer;

        protected Action<CTRPacket, bool, CTRBaseProtocol> _sendPacketShortFrame;
        protected Action<CTRPacket, bool, CTRBaseProtocol> _sendPacketLongFrame;
        protected Func<byte[]> _receivePacket;

        public CtrTaskBase(PhysicalLayer physicalLayer, CtrFieldBase[] attributes, CtrSettings settings, IDevice device)
        {
            _physicalLayer = physicalLayer;
            _attributes = attributes;
            _device = device;
            _model = device.Model;
            _settings = settings;
            _mreHandshaked = new ManualResetEvent(false);

            int shortFramePacketSize = CtrHelper.GetShortFramePacketSize(_device);
            _receivedBuffer = new byte[shortFramePacketSize];

            _physicalLayer.DataReceived += _physicalLayer_DataReceived;

            _sendPacketShortFrame = (packet, encrypted, protocol) =>
            {
                _mreHandshaked.Reset();
                _receivedBytes = 0;
                SendFrame(packet, encrypted, protocol);
            };

            _sendPacketLongFrame = (packet, encrypted, protocol) =>
            {
                _mreHandshaked.Reset();
                _receivedBytes = 0;
                SendLongFrame(packet, encrypted, protocol);
            };

            _receivePacket = () =>
            {
                for (int retry = 0; retry < _settings.ConnectionRetries; ++retry)
                {
                    if (!_mreHandshaked.WaitOne(Convert.ToInt32(_settings.Timeout)))
                    {
                        FlushFrame();
                        continue;
                    }
                    return _receivedBuffer;
                }

                throw new TimeoutException();
            };
        }

        private void SendFrame(CTRPacket packets, bool encrypted, CTRBaseProtocol protocol)
        {
            _dataToSend = protocol.BuildPackToSend(packets, encrypted);
            FlushFrame();
        }

        private void SendLongFrame(CTRPacket packets, bool encrypted, CTRBaseProtocol protocol)
        {
            _dataToSend = protocol.BuildPackToSendLongFrame(packets, encrypted);
            FlushFrame();
        }

        private void FlushFrame()
        {
            using (TSM.Buffer buff = new TSM.Buffer((uint)_dataToSend.Length, 0, 0))
            {
                buff.End = 0;
                foreach (byte b in _dataToSend)
                    buff.Put(b);
                _physicalLayer.Send(buff);
            }
        }

        private void _physicalLayer_DataReceived(object sender, DataEventArgs e)
        {
            try
            {
                for (int i = _receivedBytes; i < e.Buf.Length; i++)
                {
                    _receivedBuffer[_receivedBytes++] = e.Buf[i];
                    int shortFramePacketSize = CtrHelper.GetShortFramePacketSize(_device);
                    if (_receivedBytes == shortFramePacketSize)
                    {
                        e.Buf.End = 0;
                        _mreHandshaked.Set();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ReleaseHandlers()
        {
            _physicalLayer.DataReceived -= _physicalLayer_DataReceived;
        }
    }
}