using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using TSM;
using TSM.IEC21;

namespace RETIAMM.Comm.IEC21.Layers
{
    public class IEC21Layer : ConnectableLayerBase<IEC21Settings>
    {
        private const int DisconnectionTimeoutMSecs = 3000;

        public TSM.IEC21.Connection Connection { get; protected set; }

        public override bool IsConnected { get; protected set; }

        public override void Connect(IEC21Settings settings, ILowerLayer lowerLayer)
        {
            Disconnect(settings);

            IDisposable connection = ConnectRetry(settings.ConnectionRetries, () =>
            {
                try
                {
                    TSM.IEC21.Connection cnnIEC21;

                    if (IsConnected && settings.KeepConnectionOpened)
                        cnnIEC21 = new TSM.IEC21.Connection(lowerLayer, settings.MaxPDU,
                                                            Convert.ToUInt32(settings.Timeout, CultureInfo.InvariantCulture),
                                                            Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture),
                                                            TSM.IEC21.ProtocolNuance.ModeC_MeteRSit_DomusNext_182);
                    else

                        cnnIEC21 = TSM.IEC21.Connection.Connect(lowerLayer, string.Empty,
                                                                TSM.IEC21.ProtocolNuance.ModeC_MeteRSit_DomusNext_182,
                                                                settings.MaxPDU,
                                                                Convert.ToUInt32(settings.Timeout, CultureInfo.InvariantCulture),
                                                                Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture));

#pragma warning disable CS0612 // Type or member is obsolete
                    cnnIEC21.Flags = settings.KeepConnectionOpened ? TSM.IEC21.ImplementationFlag.KeepOpenAtDispose : 0;
#pragma warning restore CS0612 // Type or member is obsolete

                    return cnnIEC21;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            });

            Connection = (TSM.IEC21.Connection)connection;
            IsConnected = true;
        }

        public override void Disconnect(IEC21Settings settings)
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
                    Connection.With(x => x.Dispose());
                }
                catch
                {
                    //intentionally empty
                }
                finally
                {
                    mreDisconnectionEnded.Set();
                }
            },ToString());

            thDisconnect.Start();
            if (!mreDisconnectionEnded.WaitOne(DisconnectionTimeoutMSecs))
                thDisconnect.Abort();
        }

        public override void Dispose()
        {
            Disconnect(null);
        }
    }
}