using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;

namespace RETIAMM.Common.Services
{
    public abstract class WCFClientProxy<TClient, TChannel> : IDisposable
        where TClient : ClientBase<TChannel>, new()
        where TChannel : class
    {
        protected string RemoteAddress { get; private set; }

        protected WCFClientProxy(string remoteAddress)
        {
            RemoteAddress = remoteAddress;
            Client = OnCreateClient();
        }

        protected abstract TClient OnCreateClient();

        protected TClient Client
        {
            get;
            private set;
        }

        public virtual void Dispose()
        {
            try
            {
                if (Client != null)
                {
                    if (Client.State != CommunicationState.Faulted)
                    {
                        Client.Close();
                    }
                    else
                    {
                        Client.Abort();
                    }
                }
            }
            catch (CommunicationException)
            {
                Client.Abort();
            }
            catch (TimeoutException)
            {
                Client.Abort();
            }
            catch (Exception)
            {
                Client.Abort();
                throw;
            }
            finally
            {
                Client = null;
            }
        }
    }
}