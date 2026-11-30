using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    public class CtrWriteTask : CtrTaskBase
    {
        public CtrWriteTask(PhysicalLayer physicalLayer, CtrFieldBase[] attributes, CtrSettings settings, IDevice device)
            : base(physicalLayer, attributes, settings, device)
        {
        }

        protected override void OnStartTask(IAsyncResult<CtrFieldBase[]> asyncResult)
        {
            try
            {
                for (int i = 0; i < _attributes.Length; ++i)
                {
                    CtrFieldBase attribute = _attributes[i];
                    try
                    {
                        List<CTRPacket> packetsWrite = new List<CTRPacket>();
                        CTRBaseStrategy strategy;
                        try
                        {
                            strategy = CtrHelper.GetStrategy(attribute.Device.Model);

                            switch (attribute.WriteMode)
                            {
                                case CTRWriteModes.Register:
                                    {
                                        GeneralPacket setPacket = attribute.RetrieveSetPacket(attribute.IsFirstItem, attribute.IsLastItem);
                                        packetsWrite.Add(strategy.CTRProtocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, setPacket));
                                    }
                                    break;

                                case CTRWriteModes.ExecuteDirect:
                                    {
                                        StrategyResult sr = new StrategyResult();
                                        BaseStrategy.Request kind = attribute.FetchStrategyResult(sr);
                                        strategy.ExecuteRequest(kind, sr, _device.Model.User0Password, _sendPacketShortFrame, _receivePacket);
                                        continue;
                                    }

                                case CTRWriteModes.ExecuteByPreparing:
                                    packetsWrite.AddRange(attribute.RetrieveExecPacket());
                                    break;

                                case CTRWriteModes.UpdateFirmware:
                                    {
                                        StrategyResult sr = new StrategyResult();
                                        strategy.PerformFirmwareUpdate((string)attribute.Value, _device.Model.User0Password, sr, _sendPacketShortFrame, _sendPacketLongFrame, _receivePacket);
                                    }
                                    continue;

                                default:
                                    throw new CtrBeforeConversationException(string.Format("Unsupported WriteMode for CTR attribute '{0}'", attribute.Name));
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new CtrBeforeConversationException(ex.Message, ex);
                        }

                        foreach (CTRPacket packetWrite in packetsWrite)
                        {
                            _sendPacketShortFrame(packetWrite, true, strategy.CTRProtocol);
                            _receivePacket();

                            CTRPacket packetReponse = new CTRPacket();
                            if (UnpackHelper.Unpack(ref packetReponse, _receivedBuffer, _receivedBytes, attribute.Device.Model) <= 0)
                                throw new CriticalValueException("Unpack has returned a 0 or negative outcome");

                            StatoPacchetto pktStatus = strategy.CTRProtocol.ValidaPacchettoRx(packetReponse, new CTRFunctions[] { CTRFunctions.APP_ACK, CTRFunctions.APP_ACK_V8 }, CTRStructs.NONE);
                            if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                            {
                                TULogger.WriteError("Fail on write:{0} - Return: NACK({1:X2})", attribute.Name, packetReponse.packetData[0]);
                                throw new CriticalValueException(string.Format("Write action on CTR attribute '{0}' has returned NACK({1:X2})", attribute.Name, packetReponse.packetData[0]));
                            }
                            else if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                            {
                                TULogger.WriteError("Fail on write:{0} - Return an unexpected response", attribute.Name);
                                throw new CriticalValueException(string.Format("Write action on CTR attribute '{0}' has returned an unexpected response", attribute.Name));
                            }
                            else
                            {
                                TULogger.WriteInfo("Successfully written:{0}", attribute.Name);
                            }
                        }
                    }
                    catch (CtrBeforeConversationException ex)
                    {
                        TULogger.WriteError(ex);
                        attribute.Invalidate(ex);
                    }
                    catch (CriticalValueException ex)
                    {
                        TULogger.WriteError(ex);
                        attribute.Invalidate(ex);
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError(ex);
                        attribute.Invalidate(new CriticalValueException(ex));
                    }
                }

                asyncResult.SetAsCompleted(_attributes, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
            finally
            {
                ReleaseHandlers();
            }
        }

        protected override CtrFieldBase[] DefaultResult { get { return _attributes; } }
    }
}
