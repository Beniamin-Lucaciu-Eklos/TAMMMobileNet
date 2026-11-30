using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Devices;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class PM1LogBookCaptureObjects
    {
        private object[] Content { get; set; }

        public PM1LogBookCaptureObjects(object[] content)
        {
            Initialize(content);
        }

        private void Initialize(object[] content)
        {
            Content = content;

            if(content.Length == 8)
            {
                ParseUnits2014Format();
            } 
            else
            {
                ParseUnits2016Format();
            }            
        }

        private void ParseUnits2014Format()
        {
            uint seconds = Convert.ToUInt32(Content[0]);
            UnixTime = seconds.UnixSecondsToLocalTime();

            CurrentDiagnostics = new CurrentDiagnosticsFlags();
            //EX999     CurrentDiagnosticsForUniTSAttribute.ParseRawValue(Convert.ToUInt16(Content[1]), CurrentDiagnostics);

            //EX999 NetworkStatus = new DLMSPM1NetworkStatus((DLMSPM1NetworkStatusMode)Convert.ToUInt16(Content[2]));

            PeerMacAddress = (byte[])Content[3];

            ReceivedRSSI = new PM1RSSI((byte)(Convert.ToByte(Content[4]) & 0x3F));

            PhyTransmittingERPower = new PM1ERPower((byte)(Convert.ToByte(Content[6]) & 0x3F));
        }

        private void ParseUnits2016Format()
        {
            uint seconds = Convert.ToUInt32(Content[0]);
            UnixTime = seconds.UnixSecondsToLocalTime();

            CurrentDiagnostics = new CurrentDiagnosticsFlags();
            //EX999     CurrentDiagnosticsForUniTSAttribute.ParseRawValue(Convert.ToUInt16(Content[2]), CurrentDiagnostics);

            //EX999 NetworkStatus = new DLMSPM1NetworkStatus((DLMSPM1NetworkStatusMode)Convert.ToUInt16(Content[3]));

            PeerMacAddress = (byte[])Content[4];

            ReceivedRSSI = new PM1RSSI((byte)(Convert.ToByte(Content[5]) & 0x3F));

            PhyTransmittingERPower = new PM1ERPower((byte)(Convert.ToByte(Content[7]) & 0x3F));
        }

        public DateTime UnixTime { get; private set; }
        public CurrentDiagnosticsFlags CurrentDiagnostics { get; private set; }
        //EX999 public DLMSPM1NetworkStatus NetworkStatus { get; private set; }
        public byte[] PeerMacAddress { get; private set; }
        public PM1RSSI ReceivedRSSI { get; private set; }
        public PM1ERPower PhyTransmittingERPower { get; private set; }
    }
}
