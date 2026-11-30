using RETIAMM.Common;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using TSM;

namespace RETIAMM.Comm.Enigma.Layers
{
    public class EnigmaLayer : ConnectableLayerBase<EnigmaSettings>
    {
        private const int DisconnectionTimeoutMSecs = 3000;

        public EnigmaConnection Connection { get; private set; }

        public override bool IsConnected { get; protected set; }

        public override void Connect(EnigmaSettings settings, ILowerLayer lowerLayer)
        {
            Disconnect(settings);

            if (Connection == null)
            {
                IDisposable connection = ConnectRetry(settings.ConnectionRetries, () =>
                {
                    try
                    {
                        EnigmaConnection ch = new EnigmaConnection(lowerLayer, settings.MaxPDU, settings.Timeout, Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture));
                        return ch;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                });

                Connection = (EnigmaConnection)connection;
            }

            IsConnected = true;
        }

        public override void Disconnect(EnigmaSettings settings)
        {
            if (Connection != null && !settings.With(x => x.KeepConnectionOpened))
            {
                try
                {
                    SafeDisconnect();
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

        private void SafeDisconnect()
        {
            if (Connection == null)
                return;

            ManualResetEvent mreDisconnectionEnded = new ManualResetEvent(false);

            Thread thDisconnect = this.CreateLocalizedBackgroundThread(() =>
            {
                try
                {
                    if (Connection != null)
                    {
                        Connection.Dispose();
                    }
                }
                catch (ThreadAbortException)
                {
                    TULogger.WriteError("Enigma connection: Unable to safely disconnect");
                    //intentionally empty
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
            }, ToString());

            thDisconnect.Start();

            if (!mreDisconnectionEnded.WaitOne(DisconnectionTimeoutMSecs))
                thDisconnect.Abort();

            mreDisconnectionEnded.WaitOne();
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