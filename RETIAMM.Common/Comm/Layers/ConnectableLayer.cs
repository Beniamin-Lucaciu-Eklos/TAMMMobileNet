using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Common.Comm.Layers
{
    public abstract class ConnectableLayerBase<T> : IConnectableLayer<T> where T : ILayerSettings
    {
        protected IDisposable ConnectRetry(int retries, Func<IDisposable> connect)
        {
            while (retries-- > -1)
            {
                try
                {
                    return connect();
                }
                catch (TSMStabilizedException)
                {
                    continue;
                }
                catch (TimeoutException)
                {
                    continue;
                }
                catch
                {
                    throw;
                }
            }

            throw new TimeoutException();
        }

        protected void ConnectRetry(int retries, Func<IAsyncResult> beginConnect, AsyncCallback endConnect)
        {
            while (retries-- > -1)
            {
                try
                {
                    endConnect(beginConnect());
                    return;
                }
                catch (TSMStabilizedException)
                {
                    continue;
                }
                catch (TimeoutException)
                {
                    continue;
                }
                catch
                {
                    throw;
                }
            }

            throw new TimeoutException();
        }

        public abstract void Connect(T settings, ILowerLayer lowerLayer);

        public abstract void Disconnect(T settings);

        public abstract bool IsConnected { get; protected set; }

        public abstract void Dispose();
    }
}
