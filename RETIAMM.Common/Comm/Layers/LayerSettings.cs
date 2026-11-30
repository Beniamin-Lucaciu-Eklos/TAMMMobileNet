using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Comm.Layers
{
    public abstract class LayerSettingsBase : ILayerSettings
    {
        private Func<bool> _keepConnectionOpened;
        private Func<bool> _keepPhysicalLayerOpened;

        public LayerSettingsBase(int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings,
                                    Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
        {
            Timeout = timeout;
            OverallTimeout = null;
            ConnectionRetries = connectionRetries;
            PhysicalSettings = physicalSettings;
            _keepConnectionOpened = keepConnectionOpened;
            _keepPhysicalLayerOpened = keepPhysicalLayerOpened;
        }

        public int Timeout { get; protected set; }

        public int? OverallTimeout { get; set; }

        public int ConnectionRetries { get; protected set; }

        public IPhysicalConnectionSettings PhysicalSettings { get; protected set; }

        public bool KeepConnectionOpened { get { return _keepConnectionOpened(); } }

        public bool KeepPhysicalLayerOpened { get { return _keepPhysicalLayerOpened(); } }

        public abstract T ShallowCopy<T>() where T : ILayerSettings;

        public void Assign(int timeout, int retries)
        {
            Timeout = timeout;
            ConnectionRetries = retries;
        }

        public T ForForcedDisconnection<T>() where T : ILayerSettings
        {
            Func<bool> keepConnectionOpened = _keepConnectionOpened;
            Func<bool> keepPhysicalLayerOpened = _keepPhysicalLayerOpened;
            try
            {
                _keepConnectionOpened = () => false;
                _keepPhysicalLayerOpened = () => false;

                T shallowCopy = ShallowCopy<T>();
                return shallowCopy;
            }
            finally
            {
                _keepConnectionOpened = keepConnectionOpened;
                _keepPhysicalLayerOpened = keepPhysicalLayerOpened;
            }
        }
    }
}
