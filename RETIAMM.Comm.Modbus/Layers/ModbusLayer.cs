using RETIAMM.Comm.Modbus.Helpers;
using RETIAMM.Common;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using TSM;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Modbus.Layers
{
    public class ModbusLayer : ConnectableLayerBase<ModbusSettings>
    {
        private const int DisconnectionTimeoutMSecs = 3000;

        public ModBus.Connection Connection { get; private set; }

        public override bool IsConnected { get; protected set; }

        public override void Connect(ModbusSettings settings, ILowerLayer lowerLayer)
        {
            Disconnect(settings);

            IDisposable connection = ConnectRetry(settings.ConnectionRetries, () => CreateModbusConnection(settings, lowerLayer));
            Connection = (ModBus.Connection)connection;

            IsConnected = true;
        }

        private ModBus.Connection CreateModbusConnection(ModbusSettings settings, ILowerLayer lowerLayer)
        {
            ModBus.Connection cnnModbus;
            try
            {
                cnnModbus = CreateModbusFIOClearConnection(settings, lowerLayer);

                return cnnModbus;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private ModBus.Connection CreateModbusFIOClearConnection(ModbusSettings settings, ILowerLayer lowerLayer)
        {
            RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "MODBUS LAYER - CreateModbusFIOClearConnection");

            var scClear = new ModBus.SecurityContext.NoCryptNoAuth(settings.ModbusMode);
            ModBus.Connection cnnModbus = ModBus.CreateConnection(lowerLayer, (byte)settings.Slave, scClear, settings.MaxPDU,
                                                         Convert.ToUInt32(settings.Timeout, CultureInfo.InvariantCulture),
                                                         Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture));

            settings.Identity.CommSessionData.CurrentCommunicationMode = CommunicationMode.Clear;

            return cnnModbus;
        }

        private bool TryModbusFIO2PublicIdentification(ModbusSettings settings, ILowerLayer lowerLayer)
        {
            try
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "MODBUS LAYER - TryModbusFIO2PublicIdentification");

                var scClearTCP = new ModBus.SecurityContext.NoCryptNoAuth(ModBus.Mode.TCP);

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    using (ModBus.Connection cnnModbus = ModBus.CreateConnection(lowerLayer, (byte)settings.Slave, scClearTCP, settings.MaxPDU,
                                                                 Convert.ToUInt32(settings.Timeout, CultureInfo.InvariantCulture),
                                                                 Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture)))
                    {
                        byte[] transID = new byte[] { 1, 0 };
                        byte[] protocolID = new byte[] { 0, 0 };
                        byte[] length = new byte[] { 2, 0 };
                        byte slave = 0;
                        byte functionCode = 0x41;
                        byte[] byRequest;

                        using (MemoryStream ms = new MemoryStream())
                        {
                            ms.WriteBigEndian(transID);
                            ms.WriteBigEndian(protocolID);
                            ms.WriteBigEndian(length);
                            ms.WriteByte(slave);
                            ms.WriteByte(functionCode);
                            byRequest = ms.ToArray();
                        }

                        byte[] byResponse = cnnModbus.Generic(functionCode, byRequest);

                        string productID, serialNumber;
                        byte[] firmwareID, cryptedFrameCounter;

                        ParseHelper.ParseFIO2IdentificationAnswer(byResponse, out productID, out firmwareID, out serialNumber, out cryptedFrameCounter);
                        uint frameCounter = ModBus.SecurityContext.GCM.DecryptLocalFrameCounter(settings.Key.ToByteArrayWithZerosIfNull(), serialNumber, cryptedFrameCounter);

                        settings.Identity.SerialNumber.SetValue(serialNumber);
                        settings.Identity.FirmwareVersion.SetValue(firmwareID.ToASCIIDecodedStringNullIfEmpty());
                        settings.Identity.IMFrameCounter.SetValue(frameCounter);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return false;
            }
        }

        public override void Disconnect(ModbusSettings settings)
        {
            if (Connection != null && !settings.With(x => x.KeepConnectionOpened))
            {
                try
                {
                    SafeDisconnect(settings);
                }
                catch
                {
                    //intentionally empty
                }
                finally
                {
                    Connection = null;
                    IsConnected = false;
                }
            }
        }

        private void SafeDisconnect(ModbusSettings settings)
        {
            if (Connection == null)
                return;

            ManualResetEvent mreDisconnectionEnded = new ManualResetEvent(false);

            Thread thDisconnect = Thread.CurrentThread.CreateLocalizedBackgroundThread(() =>
            {
                try
                {
                    ModBus.SecurityContext.GCM gcm = Connection.SecurityContext as ModBus.SecurityContext.GCM;
                    if (gcm != null)
                    {
                        settings.With(x => x.Identity).With(x => x.IMFrameCounter).With(x => x.SetValue(gcm.GetLocalFrameCounter(Connection)));
                    }
                    else
                        settings.Identity.IMFrameCounter.SetValue(0);

                    Connection.With(x => x.Dispose());
                }
                catch (ThreadAbortException)
                {
                    TULogger.WriteError("Modbus connection: Unable to safely disconnect");
                    //intentionally not rethrown
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
                finally
                {
                    Connection = null;
                    mreDisconnectionEnded.Set();
                }
            }
        , ToString());

            thDisconnect.Start();
            if (!mreDisconnectionEnded.WaitOne(DisconnectionTimeoutMSecs))
                thDisconnect.Abort();
        }

        public override void Dispose()
        {
            try
            {
                Disconnect(null);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}