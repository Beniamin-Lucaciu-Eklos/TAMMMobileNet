using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Events;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using ThreadingTimer = System.Threading.Timer;
using TaskExecutionCanceledException = RETIAMM.Common.Apm.TaskExecutionCanceledException;

namespace RETIAMM.Common.Apm
{
    public abstract class TaskBase<TResult> : ITask<TResult>
    {
        private readonly object _syncRoot = new object();
        protected ITask _nestedTask;
        protected ManualResetEvent _nestedTaskInProgress;
        private readonly ManualResetEvent _cancelable;
        private readonly ManualResetEvent _uiVisibility;
        protected ManualResetEvent _canceled;
        private Thread _worker;
        private readonly ThreadingTimer _tmrCancelTimeout;
        private readonly ThreadingTimer _tmrTaskTimeout;
        private IAsyncResult<TResult> _ar;

        public TaskBase()
        {
            _nestedTaskInProgress = new ManualResetEvent(false);
            _cancelable = new ManualResetEvent(true);
            _uiVisibility = new ManualResetEvent(true);
            _canceled = new ManualResetEvent(false);
            _tmrCancelTimeout = new ThreadingTimer(TmrCancelTimeout_Elapsed, null, Timeout.Infinite, Timeout.Infinite);
            _tmrTaskTimeout = new ThreadingTimer(TmrTaskTimeout_Elapsed, null, Timeout.Infinite, Timeout.Infinite);
            ProgressChanged = new WeakActionEvent<TaskProgressChangedEventArgs>();
            CancelableChanged = new WeakActionEvent<EventArgs>();
            UIVisibilityChanged = new WeakActionEvent<TaskProgressUIVisibilityEventArgs>();
            ProgressRequestConfirmation = new WeakActionEvent<TaskProgressRequestConfirmationEventArgs>();
            IsProgressIndeterminate = true;
        }

        public ITaskResult<TResult> ExecuteSync()
        {
            lock (_syncRoot)
            {
                _ar = new AsyncResult<TResult>(this, null, null);
                StartTask(_ar);
                return End(_ar);
            }
        }

        public ITaskResult<TNestedResult> ExecuteNested<TNestedResult>(ITask<TNestedResult> nestedTask)
        {
            ITaskResult<TNestedResult> results;

            if (_nestedTaskInProgress.WaitOne(0))
            {
                results = new TaskResult<TNestedResult>(default(TNestedResult), false, new InvalidOperationException());
            }
            else
            {
                lock (_syncRoot)
                {
                    _nestedTaskInProgress.Set();
                    try
                    {
                        _nestedTask = nestedTask;
                        _nestedTask.ProgressChanged += new Action<TaskProgressChangedEventArgs>(eProgress => OnProgressChanged(eProgress));
                        _nestedTask.CancelableChanged += new Action<EventArgs>(eCancelable => OnCancelableChanged(eCancelable));
                        _nestedTask.UIVisibilityChanged += new Action<TaskProgressUIVisibilityEventArgs>(eUIVisible => OnUIVisibilityChanged(eUIVisible));
                        results = nestedTask.ExecuteSync();
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                    finally
                    {
                        _nestedTask = null;
                        _nestedTaskInProgress.Reset();
                        ChangeCancelable(true);
                    }
                }
            }

            return results;
        }

        public virtual IAsyncResult<TResult> Begin(Action<IAsyncResult<TResult>> callback, int? overallTimeout)
        {
            lock (_syncRoot)
            {
                if (overallTimeout != null && overallTimeout > 0)
                    _tmrTaskTimeout.Change(overallTimeout.Value, Timeout.Infinite);
                else
                    _tmrTaskTimeout.Change(Timeout.Infinite, Timeout.Infinite);

                _ar = new AsyncResult<TResult>(this, callback, null);
                _worker = this.CreateLocalizedBackgroundThread(() => StartTask(_ar), ToString());
                _worker.Start();
                return _ar;
            }
        }

        public virtual ITaskResult<TResult> End(IAsyncResult<TResult> asyncResult)
        {
            try
            {
                return new TaskResult<TResult>(asyncResult.EndInvoke(), _canceled.WaitOne(0), null);
            }
            catch (ThreadAbortException)
            {
                return new TaskResult<TResult>(GetDefaultResult(), _canceled.WaitOne(0), new TaskExecutionCanceledException());
            }
            catch (Exception ex)
            {
                return new TaskResult<TResult>(GetDefaultResult(), _canceled.WaitOne(0), ex);
            }
        }

        private void StartTask(object asyncResult)
        {
            AsyncResult<TResult> ar = (AsyncResult<TResult>)asyncResult;
            try
            {
                OnStartTask(ar);
            }
            catch (ThreadAbortException)
            {
                ar.SetAsCompleted(new TaskExecutionCanceledException(), false);
            }
            catch (Exception ex)
            {
                ar.SetAsCompleted(ex, false);
            }
        }

        protected abstract void OnStartTask(IAsyncResult<TResult> asyncResult);

        public bool Cancelable { get { return _cancelable.WaitOne(0); } }

        protected void ChangeCancelable(bool cancelable)
        {
            if (cancelable)
                _cancelable.Set();
            else
                _cancelable.Reset();

            OnCancelableChanged(new EventArgs());
        }

        public bool Canceled { get { return _canceled.WaitOne(0); } }

        public virtual void Cancel(int timeoutMsecs)
        {
            if (_nestedTaskInProgress.WaitOne(0))
            {
                _nestedTask.Cancel(timeoutMsecs);
                ChangeCancelable(false);
            }
            else if (_ar != null && !_ar.IsCompleted && _cancelable.WaitOne(0) && !_canceled.WaitOne(0))
            {
                if (timeoutMsecs > 0)
                {
                    _tmrCancelTimeout.Change(timeoutMsecs, Timeout.Infinite);
                }

                ChangeCancelable(false);
                _canceled.Set();
            }
        }

        private void TmrCancelTimeout_Elapsed(object state)
        {
            try
            {
                _worker.With(x => x.Abort());
            }
            catch
            {
                //intentionally empty
            }
        }

        private void TmrTaskTimeout_Elapsed(object state)
        {
            try
            {
                _worker.With(x => x.Abort());
            }
            catch
            {
                //intentionally empty
            }
        }

        public bool CanPerform(string description, int percentage)
        {
            if (!Canceled)
            {
                OnProgressChanged(description, percentage);
                return true;
            }
            else
                return false;
        }

        public void RequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest)
        {
            if (!Canceled)
            {
                OnProgressRequestConfirmation(eProgressRequest);
            }
        }

        private TResult GetDefaultResult()
        {
            TResult defaultResult;
            try
            {
                defaultResult = DefaultResult;
            }
            catch
            {
                defaultResult = default(TResult);
            }
            return defaultResult;
        }

        protected abstract TResult DefaultResult { get; }

        public int ProgressPercentage { get; private set; }

        public WeakActionEvent<TaskProgressChangedEventArgs> ProgressChanged { get; set; }

        protected void OnProgressChanged(string progressDescription, int progressPercentage)
        {
            OnProgressChanged(new TaskProgressChangedEventArgs(progressDescription, progressPercentage));
        }

        protected void OnProgressChanged(TaskProgressChangedEventArgs eProgress)
        {
            ProgressPercentage = eProgress.ProgressPercentage;
            ProgressDescription = eProgress.ProgressDescription;

            WeakActionEvent<TaskProgressChangedEventArgs> progressHandler = ProgressChanged;
            if (progressHandler != null)
            {
                progressHandler.Invoke(eProgress);
            }
        }

        public WeakActionEvent<EventArgs> CancelableChanged { get; set; }

        protected void OnCancelableChanged(EventArgs e)
        {
            WeakActionEvent<EventArgs> handler = CancelableChanged;
            if (handler != null)
            {
                handler.Invoke(e);
            }
        }

        public WeakActionEvent<TaskProgressRequestConfirmationEventArgs> ProgressRequestConfirmation { get; set; }

        protected void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest)
        {
            WeakActionEvent<TaskProgressRequestConfirmationEventArgs> handler = ProgressRequestConfirmation;
            if (handler != null)
            {
                handler.Invoke(eProgressRequest);
            }
        }

        public bool IsProgressIndeterminate { get; set; }

        public string ProgressDescription { get; protected set; }

        public bool IsUIVisible { get { return _uiVisibility.WaitOne(0); } }

        protected void ChangeUIVisibility(bool isUIVisible)
        {
            if (isUIVisible)
                _uiVisibility.Set();
            else
                _uiVisibility.Reset();

            OnUIVisibilityChanged(new TaskProgressUIVisibilityEventArgs(isUIVisible));
        }

        public WeakActionEvent<TaskProgressUIVisibilityEventArgs> UIVisibilityChanged { get; set; }

        public bool Completed
        {
            get
            {
                return _ar != null && _ar.IsCompleted;
            }
        }

        protected void OnUIVisibilityChanged(TaskProgressUIVisibilityEventArgs e)
        {
            WeakActionEvent<TaskProgressUIVisibilityEventArgs> handler = UIVisibilityChanged;
            if (handler != null)
            {
                handler.Invoke(e);
            }
        }

        protected void ThrowIfCanceled()
        {
            if (Canceled)
            {
                throw new TaskExecutionCanceledException();
            }
        }

        protected void WaitWithProgress(int seconds, string waitMessage)
        {
            bool previousIsProgressIndeterminate = IsProgressIndeterminate;
            IsProgressIndeterminate = false;

            try
            {
                for (int i = 0; i < seconds; i++)
                {
                    Thread.Sleep(1000);
                    int progress = (i + 1) * 100 / seconds;
                    if (!CanPerform(waitMessage, progress))
                    {
                        ThrowIfCanceled();
                    }
                }
            }
            finally
            {
                IsProgressIndeterminate = previousIsProgressIndeterminate;
            }
        }

        protected void Wait(int seconds, string waitMessage)
        {
            for (int i = 0; i < seconds; i++)
            {
                if (!CanPerform(waitMessage, 100))
                {
                    ThrowIfCanceled();
                }
                Thread.Sleep(1000);
            }
        }

        public void Dispose()
        {
            try
            {
                _tmrCancelTimeout.With(x => x.Dispose());
                _tmrTaskTimeout.With(x => x.Dispose());
                _nestedTaskInProgress.With(x => x.Dispose());
                _cancelable.With(x => x.Dispose());
                _canceled.With(x => x.Dispose());
                _uiVisibility.With(x => x.Dispose());
                _worker.With(x => x.Abort());
            }
            catch
            {
                //intentionally empty
            }
        }
    }
}