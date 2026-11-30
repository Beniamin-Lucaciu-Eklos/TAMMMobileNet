namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSPP4Status
    {
        public bool RfMode { get; private set; }
        public bool NetworkAttachError { get; private set; }
        public bool SACConnection { get; private set; }
        public bool Orphan { get; private set; }
        public bool StrategyBit4 { get; private set; }
        public bool StrategyBit5 { get; private set; }
        public bool LocalCommunication { get; private set; }
        public bool CommunicationTimeout { get; private set; }

        public void SetPP4StatusValues(ushort value)
        {
            RfMode = (value & 0x0001) != 0;
            NetworkAttachError = (value & 0x0002) != 0;
            SACConnection = (value & 0x0004) != 0;
            Orphan = (value & 0x0008) != 0;
            StrategyBit4 = (value & 0x0010) != 0;
            StrategyBit5 = (value & 0x0020) != 0;
            LocalCommunication = (value & 0x0040) != 0;
            CommunicationTimeout = (value & 0x0080) != 0;
        }
    }
}
