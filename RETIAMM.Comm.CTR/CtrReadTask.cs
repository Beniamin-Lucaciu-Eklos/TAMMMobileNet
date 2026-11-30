using RETIAMM.Common;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.Attributes;
using RETIAMM.Contracts;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr
{
    public class CtrReadTask : CtrTaskBase
    {
        public CtrReadTask(PhysicalLayer physicalLayer, CtrFieldBase[] attributes, CtrSettings settings, IDevice device)
            : base(physicalLayer, attributes, settings, device)
        {
        }

        protected override void OnStartTask(IAsyncResult<CtrFieldBase[]> asyncResult)
        {
            try
            {
                foreach (CtrFieldBase attribute in _attributes)
                {
                    try
                    {
                        List<CTRPacket> packetResponses = new List<CTRPacket>();
                        CTRBaseStrategy strategy = CtrHelper.GetStrategy(attribute.Device.Model);

                        attribute.InitializePacketsForReading();

                        CTRPacket packetRequest;
                        while ((packetRequest = attribute.FetchNextPacketForReading()) != null)
                        {
                            if (packetRequest.byStruct == (byte)CTRStructs.ARRAY_EV)
                            {
                                bool resultFilled = false;
                                StrategyResult sr = new StrategyResult();
                                strategy.AskForEvents(1, attribute.Device.Model.User0Password, sr, ref resultFilled, _sendPacketShortFrame, _receivePacket);
                                attribute.AcquireValue(sr);
                            }
                            else
                            {
                                bool encrypted = true;
                                if (attribute is PDRAttribute)
                                    encrypted = false;

                                CTRBaseProtocol protocol = strategy.CTRProtocol;
                                _sendPacketShortFrame(packetRequest, encrypted, protocol);
                                _receivePacket();

                                CTRPacket packetReponse = new CTRPacket();
                                if (UnpackHelper.Unpack(ref packetReponse, _receivedBuffer, _receivedBytes, attribute.Device.Model) <= 0)
                                    throw new InvalidOperationException("Unpack has returned a 0 or negative outcome");
                                packetResponses.Add(packetReponse);
                                attribute.AcquireValue(packetResponses);
                            }

                            TULogger.WriteInfo("Read:{0}", attribute.Name);
                        }
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError(ex);
                        attribute.Invalidate(new CriticalValueException(string.Format("Read action on CTR attribute '{0}' has encountered an exception: [{1}] {2}", attribute.Name, ex.GetType().FullName, ex.Message ?? string.Empty)));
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
