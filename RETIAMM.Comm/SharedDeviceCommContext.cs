using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Services;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm
{
    public class SharedDeviceCommContext : DeviceCommContext
    {
        private ZveiAliveKeeper _zveiAliveKeeper;
        private DeviceCommunicator _parent;

        public SharedDeviceCommContext(DeviceCommunicator parent, IPhysicalConnectionCreator physicalConnectionCreator,
                                        Func<IAMMServiceProxy> createSvcAMM)
            : base(physicalConnectionCreator, createSvcAMM)
        {
            _parent = parent;
            _zveiAliveKeeper = new ZveiAliveKeeper(_parent, () => ZveiAliveIntervalMsecs);
        }

        public override void ForgetAdaptersAndProxies()
        {
            RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "CONTEXT - ForgetAdaptersAndProxies");
            DisposeAdapterAndService();
        }

        public override void UseDevice(IDevice device)
        {
            RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "CONTEXT - UseDevice");

            if (device.Model.Name != Adapter.With(x => x.Device.Model.Name))
            {
                ForgetAdaptersAndProxies();
                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "CONTEXT - AdaptersAndProxies");
                Adapter = DeviceAdapterFactory.Create(device, PhysicalConnectionCreator, CreateSvcAMM());
                AMMService = Adapter.AMMService;
            }
            else
            {
                Adapter.Device = device;
            }
        }

        public override void StartBackgroundWorks()
        {
            RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "CONTEXT - StartBackgroundWorks");
            if (Adapter.With(x => x.Device).With(x => x.Model).With(x => x.KeepZveiAlive))
                _zveiAliveKeeper.Play();
        }

        public override void PauseBackgroundWorks(int? timeoutMsecs)
        {
            RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "CONTEXT - PauseBackgroundWorks");
            ITaskResult<Exception> waitResult = _parent.WaitForWork(() => _zveiAliveKeeper.Pause(timeoutMsecs),
                                                null,
                                                ClientResources.GetResourceString("ClosingBackgroundTasks"),
                                                "CONTEXT");
        }

        private int ZveiAliveIntervalMsecs
        {
            get { return Adapter.With(x => x.Device).With(x => x.Model).With(x => x.ZveiAliveIntervalMsecs); }
        }

        private void DisposeAdapterAndService()
        {
            try
            {
                Adapter.With(x => x.Dispose());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
            finally
            {
                Adapter = null;
            }

            try
            {
                AMMService.With(x => x.Dispose());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
            finally
            {
                AMMService = null;
            }
        }

        public override void Dispose()
        {
            try
            {
                _zveiAliveKeeper.Dispose();
                DisposeAdapterAndService();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}
