using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;

namespace RETIAMM.Comm
{
    public class ZveiAliveKeeper : SchedulerBase, IExclusiveAccessConsumer
    {
        private const int DefaultExclusiveAccessTimeoutMsecs = 5000;

        private DeviceCommunicator _parent;
        private Func<int> _getZveiAliveIntervalMsecs;

        public ZveiAliveKeeper(DeviceCommunicator parent, Func<int> getZveiAliveIntervalMsecs)
        {
            _parent = parent;
            _getZveiAliveIntervalMsecs = getZveiAliveIntervalMsecs;
        }

        protected override int GetIntervalMsecs()
        {
            return _getZveiAliveIntervalMsecs();
        }

        public override string Caller { get { return ExclusiveAccessCaller; } }

        public string ExclusiveAccessCaller { get { return "ZveiAliveKeeper"; } }

        public int? ExclusiveAccessTimeoutMsecs { get { return DefaultExclusiveAccessTimeoutMsecs; } }

        public bool ExclusiveAccessSilently { get { return true; } }

        public ManualResetEvent ExclusiveAccessQueryCancel { get { return QueryCancel; } }

        protected override void DoScheduledWork()
        {
            try
            {
                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "{0} - START Poll - QUERY EXCLUSIVE ACCESS", ExclusiveAccessCaller);
                using (DeviceCommContextHolder commHolder = _parent.GetExclusiveAccess(this))
                {
                    if (commHolder.ContextAcquired)
                    {
                        RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "{0} - PING", ExclusiveAccessCaller);
                        using (ITask<Exception> tPing = DeviceActivityTaskFactory.CreateForPing(commHolder.Context.Adapter))
                            tPing.ExecuteSync();
                    }
                    else
                        RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "{0} - PING CANCELED", ExclusiveAccessCaller);
                }
                RETIAMMDebug.Log(DebugLogSources.DeviceCommunication, "{0} - END Poll", ExclusiveAccessCaller);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}