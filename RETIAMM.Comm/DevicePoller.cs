using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace RETIAMM.Comm
{
    public class DevicePoller : SchedulerBase, IExclusiveAccessConsumer
    {
        private const int DefaultExclusiveAccessTimeoutMsecs = 5000;

        private Func<int> _getIntervalMsecs;
        private Action _poll;
        private string _caller;

        public DevicePoller(string caller, Func<int> getIntervalMsecs, Action poll)
        {
            _caller = caller;
            _getIntervalMsecs = getIntervalMsecs;
            _poll = poll;
        }

        protected override int GetIntervalMsecs()
        {
            return _getIntervalMsecs();
        }

        public override string Caller { get { return ExclusiveAccessCaller; } }

        public string ExclusiveAccessCaller { get { return _caller; } }

        public int? ExclusiveAccessTimeoutMsecs { get { return DefaultExclusiveAccessTimeoutMsecs; } }

        public bool ExclusiveAccessSilently { get { return false; } }

        public ManualResetEvent ExclusiveAccessQueryCancel { get { return QueryCancel; } }

        protected override void DoScheduledWork()
        {
            _poll();
        }
    }
}