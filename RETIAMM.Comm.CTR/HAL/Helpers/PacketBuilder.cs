using Newtonsoft.Json;
using RETIAMM.Comm.Ctr.HAL.Common;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace RETIAMM.Comm.Ctr.HAL.Helpers
{
    public static class PacketBuilder
    {
        private static int _p_ses = 0;
        private static byte _currentWDBforSet = 0;

        public static CTRPacket BuildIdentificationPacket(IDeviceModel model, byte[] puk)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            CTRPacket packet = strategy.BuildIdentificationPacket(puk);
            return packet;
        }

        public static CTRPacket BuildAuthenticationPacketForV2(IDeviceModel model,
                                                            byte[] puk,
                                                            CTRV2IdentifAnsw identifAnsw)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            CTRPacket packet = strategy.BuildAuthenticationPacket(puk, model.KeyGarante.HexStringToByteArray(), identifAnsw);
            return packet;
        }

        public static CTRPacket BuildGetRegisterPacket(IDeviceModel model, CTRObj objId)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            return strategy.BuildGetRegisterPacket(objId, 0, 0, model.User0Password);
        }

        public static List<CTRPacket> BuildTracePackets(IDeviceModel model, CTRObj objId)
        {
            TraceCPeriod period = TraceCPeriod.period1h;

            List<CTRPacket> traceRequests = new List<CTRPacket>();
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            traceRequests.AddRange(strategy.GetTableTraceCAnyAuxPackets(objId, 0, 1, model.User0Password, (byte)period));
            return traceRequests;
        }

        public static CTRPacket BuildEventSymbolicPacket()
        {
            CTRPacket packet = new CTRPacket();
            packet.byFunct = Convert.ToByte('?');
            packet.byStruct = (byte)CTRStructs.ARRAY_EV;
            return packet;
        }

        public static GeneralPacket BuildSetPacket(IDeviceModel model, CTRObj objId, byte[] value, bool isFirstSet, bool isLastSet)
        {
            return BuildSetPack(model, objId, value, isFirstSet, isLastSet, 0);
        }

        public static GeneralPacket BuildSetPack(IDeviceModel model, CTRObj objId, byte[] value, bool isFirstSet, bool isLastSet, int qlfValue)
        {
            bool isEcor3 = model.Name.ToString().StartsWith("METERITALIA_ECOR3");
            if (isEcor3 && objId == CTRObj.RifTelSAC2)
                objId = CTRObj.RifTelSAC4;

            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            int p_ses = GetP_SES(isFirstSet, isLastSet);
            if (p_ses == 0x80 || p_ses == 0)
                _currentWDBforSet = GetNextWriteDataBlock();
            if (strategy is CTRV8_Socket_Base_Rx_Strategy)
            {
                CTRV8_Socket_Base_Rx_Strategy strategyV8 = strategy as CTRV8_Socket_Base_Rx_Strategy;
                CTRQ_WriteRegisterData wrd = strategyV8.PrepareWriteRegisterData(Convert.ToByte(p_ses & 0xff));

                wrd.byWDB = _currentWDBforSet;
                wrd.setObj(objId);

                if (qlfValue > 0)
                    wrd.setObjQlf(qlfValue);

                for (int i = 0; i < value.Length; ++i)
                    wrd.setWObjectsElementAtIndex(value[i], i + 3);

                DateTime validityDate = DateTime.Now;
                wrd.byDV = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
                wrd.byPASSW = model.User0Password;
                wrd.byNrObj = 1;
                return wrd;
            }
            else if (strategy is CTRV2_Socket_PF_Rx_Strategy)
            {
                CTRV2_Socket_PF_Rx_Strategy strategyV2PF = strategy as CTRV2_Socket_PF_Rx_Strategy;
                CTRQV2_WriteRegisterData wrd = strategyV2PF.PrepareWriteRegisterData(Convert.ToByte(p_ses & 0xff));
                wrd.setObj(objId);

                for (int i = 0; i < value.Length; ++i)
                    wrd.setWObjectsElementAtIndex(value[i], i + 3);

                wrd.byPASSW = model.User0Password;
                wrd.byNrObj = 1;
                return wrd;
            }
            else
                return null;
        }

        public static List<CTRPacket> BuildExecPackets(IDeviceModel model, string value, CTRObj objId)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            List<CTRPacket> packets = null;

            if ((model.ProtocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
                packets = BuildExecPacketsForV2(model, value, objId, strategy);
            }
            else if ((model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                packets = BuildExecPacketsForV8(model, value, objId, strategy);
            }
            else
                throw new NotImplementedException(model.ProtocolVersion.ToString());

            return packets;
        }

        private static int GetP_SES(bool isFirstSet, bool isLastSet)
        {
            if (isFirstSet && isLastSet)
                _p_ses = 0;
            if (isFirstSet == true && isLastSet == false)
                _p_ses = 128;
            if (isFirstSet == false && isLastSet == false)
                ++_p_ses;
            if (isFirstSet == false && isLastSet == true)
                _p_ses = ++_p_ses & 0x7F;
            return _p_ses;
        }

        private static byte GetNextWriteDataBlock()
        {
            return WdbManager.Instance.GetNext();
        }

        private static List<CTRPacket> BuildExecPacketsForV2(IDeviceModel model, string value, CTRObj objId, CTRBaseStrategy strategy)
        {
            List<CTRPacket> packets = new List<CTRPacket>();

            byte[] pass = model.User0Password;
            CTRV2_Socket_PF_Rx_Strategy strategyV2 = strategy as CTRV2_Socket_PF_Rx_Strategy;

            switch (objId)
            {
                case CTRObj.ClockLongFormat:
                    {
                        string[] values = value.Split(',');
                        int stato = int.Parse(values[0], CultureInfo.InvariantCulture);
                        int iValue = int.Parse(values[1], CultureInfo.InvariantCulture);
                        packets.Add(strategyV2.GetAdjustClockPacket(0, stato, iValue, model.User0Password));
                    }
                    break;
                case CTRObj.ResetCodaEventi:
                    packets.Add(strategyV2.GetResetNumeroEventiMetrologiciPacket(0, pass));
                    break;
                case CTRObj.SetConfigurationStatus:
                    ConfigurationChange cc = ConfigurationChange.DaManutenzioneANormale;
                    if (!string.IsNullOrEmpty(value))
                    {
                        int intValue = int.Parse(value);
                        switch (intValue)
                        {
                            case 1:
                                cc = ConfigurationChange.ValidaPrimaConfigurazione;
                                break;
                            case 2:
                                cc = ConfigurationChange.DaNormaleAManutenzione;
                                break;
                            case 3:
                                cc = ConfigurationChange.DaManutenzioneANormale;
                                break;
                        }
                    }
                    packets.Add(strategyV2.GetSendConfigurationStatusPacket(0, pass, cc));
                    break;
                case CTRObj.SostituzioneBatterieXpPf:
                    InfoSostituzioneBatterie[] infoBattery = new InfoSostituzioneBatterie[4];
                    string[] batteryInfoBlocks = value.Split('|');
                    for (int iB = 0; iB < 4; ++iB)
                    {
                        string[] block = batteryInfoBlocks[iB].Split(';');
                        infoBattery[iB] = new InfoSostituzioneBatterie(uint.Parse(block[1], CultureInfo.InvariantCulture), uint.Parse(block[0], CultureInfo.InvariantCulture));
                    }
                    packets.Add(strategyV2.GetCambioBatteriePacket(0, infoBattery, model.User0Password));
                    break;
                case CTRObj.ForceCall:
                    packets.Add(strategyV2.GetChiamataAlSacPacket(0, pass));
                    break;
                case CTRObj.ResetDiagnosticaV2:
                    packets.Add(strategyV2.GetResetDiagnosticaPacket(0, pass));
                    break;
            }

            return packets;
        }

        private static List<CTRPacket> BuildExecPacketsForV8(IDeviceModel model, string value, CTRObj objId, CTRBaseStrategy strategy)
        {
            List<CTRPacket> packets = new List<CTRPacket>();

            byte[] pass = model.User0Password;
            CTRV8_Socket_Base_Rx_Strategy strategyV8 = strategy as CTRV8_Socket_Base_Rx_Strategy;

            switch (objId)
            {
                case CTRObj.ClockLongFormat:
                    {
                        string[] values = value.Split(',');
                        int stato = int.Parse(values[0], CultureInfo.InvariantCulture);
                        int iValue = int.Parse(values[1], CultureInfo.InvariantCulture);
                        packets.Add(strategyV8.GetAdjustClockPacket(0, stato, iValue, model.User0Password));
                    }
                    break;
                case CTRObj.ResetCodaEventi:
                    packets.Add(strategyV8.GetDisattivaSigilloPacket(0, pass, Sigilli.EventRegisterReset));
                    packets.Add(strategyV8.GetResetNumeroEventiMetrologiciPacket(0, pass));
                    packets.Add(strategyV8.GetAttivaSigilloPacket(0, pass, Sigilli.EventRegisterReset));
                    break;
                case CTRObj.SetConfigurationStatus:
                    packets.Add(strategyV8.GetDisattivaSigilloPacket(0, pass, Sigilli.StateChange));
                    ConfigurationChange cc = ConfigurationChange.DaManutenzioneANormale;
                    if (!string.IsNullOrEmpty(value))
                    {
                        int intValue = int.Parse(value);
                        switch (intValue)
                        {
                            case 1:
                                cc = ConfigurationChange.ValidaPrimaConfigurazione;
                                break;
                            case 2:
                                cc = ConfigurationChange.DaNormaleAManutenzione;
                                break;
                            case 3:
                                cc = ConfigurationChange.DaManutenzioneANormale;
                                break;
                        }
                    }
                    packets.Add(strategyV8.GetSendConfigurationStatusPacket(0, pass, cc));
                    packets.Add(strategyV8.GetAttivaSigilloPacket(0, pass, Sigilli.StateChange));
                    break;
                case CTRObj.ForceCall:
                    packets.Add(strategyV8.GetChiamataAlSacPacket(0, pass));
                    break;
                case CTRObj.SostituzioneBatterie:
                    InfoSostituzioneBatterie[] infoBattery = new InfoSostituzioneBatterie[4];
                    string[] batteryInfoBlocks = value.Split('|');
                    for (int iB = 0; iB < 4; ++iB)
                    {
                        string[] block = batteryInfoBlocks[iB].Split(';');
                        infoBattery[iB] = new InfoSostituzioneBatterie(uint.Parse(block[1], CultureInfo.InvariantCulture), uint.Parse(block[0], CultureInfo.InvariantCulture));
                    }
                    packets.Add(strategyV8.GetCambioBatteriePacket(0, infoBattery, model.User0Password));
                    break;
                case CTRObj.FiotecFSostSens:
                    packets.Add(strategyV8.GetSostSensPacket(0, model.User0Password));
                    break;
                case CTRObj.ValveCommand:
                    ParametriComandoValvola par = JsonConvert.DeserializeObject<ParametriComandoValvola>(value);
                    packets.Add((strategyV8.getValveCommandPacket(0, par, model.User0Password)));
                    break;
                default:
                    //throw new exception
                    break;
            }

            return packets;
        }

        public static CTRPacket BuildBloccaSigilloPacket(IDeviceModel model, Sigilli sigillo)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            return strategy.GetAttivaSigilloPacket(model, sigillo);
        }

        public static CTRPacket BuildSbloccaSigilloPacket(IDeviceModel model, Sigilli sigillo)
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(model);
            return strategy.GetDisattivaSigilloPacket(model, sigillo);
        }
    }
}
