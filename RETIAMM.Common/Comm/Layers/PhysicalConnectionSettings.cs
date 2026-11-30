using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;

namespace RETIAMM.Common.Comm.Layers
{
    public class PhysicalConnectionSettings : IPhysicalConnectionSettings
    {
        public PhysicalConnectionSettings(Func<int> getBaudRate, Func<StopBits> getStopBits, Func<Handshake> getHandshake)
        {
            GetBaudRate = getBaudRate;
            GetStopBits = getStopBits;
            GetHandshake = getHandshake;
	        GetDataBits = () => 8;
			GetParity = ()=> Parity.None;
        }

		public PhysicalConnectionSettings(Func<int> getBaudRate, Func<StopBits> getStopBits, Func<Handshake> getHandshake, Func<int> getDataBits, Func<Parity> getParity )
		{
			GetBaudRate = getBaudRate;
			GetStopBits = getStopBits;
			GetHandshake = getHandshake;
			GetDataBits = getDataBits;
			GetParity = getParity;
        }

        public Func<int> GetBaudRate { get; private set; }

        public Func<StopBits> GetStopBits { get; private set; }

        public Func<Handshake> GetHandshake{ get; private set; }

		public Func<int> GetDataBits { get; private set; }

		public Func<Parity> GetParity { get; private set; }
    }
}
