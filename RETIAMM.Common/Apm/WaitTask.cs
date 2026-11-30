using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Diagnostics;
using RETIAMM.Contracts;

namespace RETIAMM.Common.Apm
{
    public class WaitTask : TaskBase<Exception>
    {
        private TimeSpan? _tsCanCancelAfter;
        private Action _doWork;
        private int? _showUIAfterMsecs;
        private string _title;
        private string _caller;

        public WaitTask(Action doWork, int? canCancelAfterMsecs,
                         int? showUIAfterMsecs, string title, string caller)
        {
            _doWork = doWork;
            _tsCanCancelAfter = canCancelAfterMsecs != null ? TimeSpan.FromMilliseconds(canCancelAfterMsecs.Value) : (TimeSpan?)null;

            _showUIAfterMsecs = showUIAfterMsecs;
            if (_showUIAfterMsecs != null)
                ChangeUIVisibility(false);

            _title = title;
            _caller = caller;
            ChangeCancelable(false);
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            Exception exOverall = null;
            ManualResetEvent mreWorkEnded = new ManualResetEvent(false);

            Thread thWork = this.CreateLocalizedBackgroundThread(() =>
            {
                try
                {
                    RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - Wait Task: inside work thread", _caller);
                    _doWork();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
                finally
                {
                    RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - Wait Task: work thread ends", _caller);
                    mreWorkEnded.Set();
                }
            }, ToString());

            try
            {
                thWork.Start();

                Stopwatch swCanCancelAfter = Stopwatch.StartNew();

                RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - Wait Task: start looping", _caller);

                while (CanPerform(_title, 0))
                {
                    if (_tsCanCancelAfter != null && swCanCancelAfter.Elapsed > _tsCanCancelAfter)
                        ChangeCancelable(true);

                    if (_showUIAfterMsecs != null
                        && swCanCancelAfter.Elapsed.TotalMilliseconds > _showUIAfterMsecs.Value
                        && !IsUIVisible)
                    {
                        ChangeUIVisibility(true);
                    }

                    if (mreWorkEnded.WaitOne(50))
                        break;
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                exOverall = ex;
            }
            finally
            {
                RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - Wait Task: end{1}",
                                    _caller, (exOverall != null ? " " + exOverall.Message : null));
                if (!mreWorkEnded.WaitOne(0))
                {
                    RETIAMMDebug.Log(DebugLogSources.TaskExecution, "{0} - Wait Task end: aborting work thread", _caller);
                    thWork.Abort();
                    thWork.Join();
                }

                asyncResult.SetAsCompleted(exOverall, false);
            }
        }

        protected override Exception DefaultResult { get { return null; } }
    }
}