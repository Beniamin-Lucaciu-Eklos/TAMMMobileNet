using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using RETIAMM.Contracts;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Services;

namespace RETIAMM.Comm
{
    public sealed class DeviceCommunicator
    {
        private static readonly Lazy<DeviceCommunicator> _communicator = new Lazy<DeviceCommunicator>(() => new DeviceCommunicator());

        public static DeviceCommunicator Instance { get { return _communicator.Value; } }

        private const int MaxWaitingForExclusiveMsecs = 15000;

        private AutoResetEvent _areContext;
        private SharedDeviceCommContext _context;
        private ITaskExecutor _taskExecutor;

        private DeviceCommunicator()
        {
            _areContext = new AutoResetEvent(true);
        }

        public void Initialize(string workingFolder, IPhysicalConnectionCreator physicalConnectionCreator,
                                        Func<IAMMServiceProxy> createSvcAMM, ITaskExecutor taskExecutor)
        {
            DeviceAdapterFactory.WorkingFolder = workingFolder;
            _context = new SharedDeviceCommContext(this, physicalConnectionCreator, createSvcAMM);
            _taskExecutor = taskExecutor;
        }

        public DeviceCommContextHolder GetExclusiveAccess(IExclusiveAccessConsumer consumer)
        {
            WaitHandle[] waitHandles = new WaitHandle[] { _areContext, consumer.ExclusiveAccessQueryCancel };

            bool acquired;

            if (consumer.ExclusiveAccessSilently)
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "GetExclusiveAccess {0} - SILENTLY BEGIN WAITING FOR ACCESS", consumer.ExclusiveAccessCaller);

                WaitHandle.WaitAny(waitHandles);
                acquired = !consumer.ExclusiveAccessQueryCancel.WaitOne(0);

                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication,
                                    "GetExclusiveAccess {0} - SILENTLY " + (acquired ? "ACQUIRED" : "NOT ACQUIRED"), consumer.ExclusiveAccessCaller);
            }
            else
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "GetExclusiveAccess {0} - WAITING FOR ACCESS - CANCEL REQUEST:{1}", consumer.ExclusiveAccessCaller, consumer.ExclusiveAccessQueryCancel.WaitOne(0));

                ITaskResult<Exception> waitResult = WaitForWork(() => WaitHandle.WaitAny(waitHandles),
                                                                MaxWaitingForExclusiveMsecs,
                                                                ClientResources.GetResourceString("ClosingBackgroundTasks"),
                                                                consumer.ExclusiveAccessCaller);
                acquired = !consumer.ExclusiveAccessQueryCancel.WaitOne(0) && !waitResult.Canceled;

                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication,
                                    "GetExclusiveAccess {0} - " + (acquired ? "ACQUIRED" : "NOT ACQUIRED"), consumer.ExclusiveAccessCaller);
            }

            if (acquired)
            {
                return new DeviceCommContextHolder(_context, () => _areContext.Set());
            }
            else
            {
                return new DeviceCommContextHolder(null, () => { });
            }
        }

        public ITaskResult<Exception> WaitForWork(Action doWork, int? timeoutMsecs, string description, string caller)
        {
            int hiddenUIWhenShortWaitingMsecs = 500;

            WaitTask tWait = new WaitTask(doWork, null, hiddenUIWhenShortWaitingMsecs, description, caller);

            ITaskResult<Exception> result = _taskExecutor.Execute(null, description, tWait, timeoutMsecs);
            return result;
        }

        public void Shutdown()
        {
            try
            {
                if (_context != null)
                    _context.Dispose();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}