using RETIAMM.Comm.Ctr.HAL.Common;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.HAL.Helpers
{
    public static class PacketParser
    {
        public class IdentificationInfo
        {
            public string PDR { get; set; }
            public string Matricola { get; set; }

            public IdentificationInfo(string pdr, string matricola)
            {
                PDR = pdr;
                Matricola = matricola;
            }
        }

        public static StrategyResult ParseGetPacket(CTRPacket answerPacket, IDeviceModel model)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            StrategyResult sr = strategy.CreateStrategyResult();
            strategy.ParseAnswer(answerPacket, sr);
            return sr;
        }

        public static StrategyResult ParseGetPacket(List<CTRPacket> answerPackets, IDeviceModel model)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            StrategyResult sr = strategy.CreateStrategyResult();
            foreach (CTRPacket answerPacket in answerPackets)
                strategy.ParseAnswer(answerPacket, sr);
            return sr;
        }

        public static StrategyResult ParseIdentificationPackets(List<CTRPacket> answerPackets, IDeviceModel model)
        {
            if ((model.ProtocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
                return ParseIdentificationPacketsV2(answerPackets, model);
            else if ((model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
                return ParseIdentificationPacketV8(answerPackets, model);
            else
                throw new ArgumentException("Unsupported ProtocolVersion '" + model.ProtocolVersion.ToString() + "'");
        }

        private static StrategyResult ParseIdentificationPacketsV2(List<CTRPacket> answerPackets, IDeviceModel model)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            StrategyResult sr = strategy.CreateStrategyResult();
            
            if (answerPackets.Count == 0)
                return null;

            CTRPacket answPack = answerPackets[0];

            CTRV2IdentifAnsw identifAnswer = new CTRV2IdentifAnsw(answPack.packetData);
            sr.LastIdentificationAnswer = identifAnswer;

            string pdr = StringByteHelper.ByteArrayToString(identifAnswer.getByPDRCopy()).Replace("\\s+", string.Empty);
            //string serialNumber = System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnswer.getMatricolaCopy()));

            if (pdr.Trim().Length != 0)
                pdr = pdr.PadLeft(14, '0');
            else
                pdr = "00000000000000";

            strategy.ParseTable(answPack, sr);
            sr.CODUTE = pdr;
            return sr;
        }

        private static StrategyResult ParseIdentificationPacketV8(List<CTRPacket> answerPackets, IDeviceModel model)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            StrategyResult sr = strategy.CreateStrategyResult();
            string value = null;
            if (answerPackets.Count == 0)
                return null;
            CTRPacket answPack = answerPackets[0];

            CTRV8IdentifAnsw identifAnswer = new CTRV8IdentifAnsw(answPack.packetData);
            value = StringByteHelper.ByteArrayToString(identifAnswer.getByPDRCopy()).Replace("\\s+", string.Empty);
            string matricola = System.Text.Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(identifAnswer.getMatricolaCopy()));
            if (value.Trim().Length != 0)
                value = value.PadLeft(14, '0');
            else
                value = "00000000000000";

            sr.CODUTE = value;
            strategy.ParseTable(answPack, sr);
            return sr;
        }

        public static StrategyResult ParseGetTraceCPacket(List<CTRPacket> answers, IDeviceModel model)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            StrategyResult sr = strategy.CreateStrategyResult();
            foreach (CTRPacket answerPacket in answers)
                strategy.ParseTableTraceCAnyAux(answerPacket, sr);
            return sr;
        }
    }
}
