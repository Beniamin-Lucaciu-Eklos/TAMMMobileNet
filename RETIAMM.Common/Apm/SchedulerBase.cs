using RETIAMM.Contracts;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Diagnostics;

namespace RETIAMM.Common.Apm
{
    public abstract class SchedulerBase : IDisposable
    {
        private object _syncRoot;
        private Thread _thScheduler;
        private ManualResetEvent _playing;
        protected ManualResetEvent _queryCancel;
        private AutoResetEvent _arePauseAcknowledged;
        private ManualResetEvent _queryShutdown;
        protected AutoResetEvent _intervalMsecsChanged;

        public SchedulerBase()
        {
            _syncRoot = new object();
            _playing = new ManualResetEvent(false);
            _queryCancel = new ManualResetEvent(false);
            _arePauseAcknowledged = new AutoResetEvent(false);
            _queryShutdown = new ManualResetEvent(false);
            _intervalMsecsChanged = new AutoResetEvent(false);
            CreateAndStartSchedulerThread();
        }

        private void CreateAndStartSchedulerThread()
        {
            RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - CreateAndStartSchedulerThread", Caller);

            _playing.Reset();
            _queryCancel.Reset();
            _arePauseAcknowledged.Reset();
            _queryShutdown.Reset();
            _intervalMsecsChanged.Reset();
            _thScheduler = this.CreateLocalizedBackgroundThread(PerformSchedule, ToString());
            _thScheduler.Start();
        }

        protected abstract int GetIntervalMsecs();

        protected abstract void DoScheduledWork();

        public void Play()
        {
            _playing.Set();
        }

        public void Pause(int? timeoutMsecs)
        {
            lock (_syncRoot)
            {
                RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - ENTER Pause", Caller);
                _playing.Reset();
                _queryCancel.Set();

                RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - WAIT FOR Pause ACK", Caller);
                if (!_arePauseAcknowledged.WaitOne(timeoutMsecs ?? 0))
                {
                    RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - Pause timeout - ABORT", Caller);
                    _thScheduler.Abort();
                    _thScheduler.Join();
                    CreateAndStartSchedulerThread();
                }

                RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - EXIT Pause", Caller);
            }
        }

        public void NotifyIntervalChanged()
        {
            _intervalMsecsChanged.Set();
        }

        private void PerformSchedule()
        {
            WaitHandle[] waitHandles = new WaitHandle[] { _queryShutdown, _playing, _queryCancel };
            try
            {
                while (true)
                {
                    RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - WAIT ANY", Caller);

                    WaitHandle.WaitAny(waitHandles);

                    if (_queryShutdown.WaitOne(0))
                        break;

                    if (_queryCancel.WaitOne(0))
                    {
                        RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - QUERY CANCEL DETECTED: ACK", Caller);
                        _queryCancel.Reset();
                        _arePauseAcknowledged.Set();
                        continue;
                    }

                    if (_playing.WaitOne(0))
                    {
                        Stopwatch swSchedule = Stopwatch.StartNew();
                        TimeSpan tsInterval = TimeSpan.FromMilliseconds(SafeGetIntervalMsecs());

                        DoScheduledWork();

                        RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - WAITING FOR ELAPSED INTERVAL", Caller);

                        while (swSchedule.Elapsed < tsInterval)
                        {
                            if (_queryShutdown.WaitOne(0)
                                || !_playing.WaitOne(0)
                                || _intervalMsecsChanged.WaitOne(0)
                                || _queryCancel.WaitOne(0))
                                break;

                            Thread.Sleep(1000);
                        }
                        RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - END WAITING FOR ELAPSED INTERVAL", Caller);
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
            finally
            {
                RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - POLL THREAD ENDS", Caller);
            }
        }

        private int SafeGetIntervalMsecs()
        {
            int pollIntervalMsecs = GetIntervalMsecs();
            pollIntervalMsecs = pollIntervalMsecs > 0 ? pollIntervalMsecs : 1000;
            return pollIntervalMsecs;
        }

        public abstract string Caller { get; }

        public ManualResetEvent QueryCancel { get { return _queryCancel; } }

        public void Dispose()
        {
            try
            {
                Pause(0);
                _queryShutdown.Set();
                _thScheduler.Join();

                _playing.Dispose();
                _queryCancel.Dispose();
                _arePauseAcknowledged.Dispose();
                _queryShutdown.Dispose();
                _intervalMsecsChanged.Dispose();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}
