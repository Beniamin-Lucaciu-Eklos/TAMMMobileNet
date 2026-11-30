using RETIAMM.Contracts.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace RETIAMM.Common.Apm
{
    public class AsyncResult<TResult> : IAsyncResult<TResult>
    {
        private const int StatePending = 0;
        private const int StateCompletedSynchronously = 1;
        private const int StateCompletedAsynchronously = 2;
        private int _completedState;

        private readonly Action<AsyncResult<TResult>> _asyncCallback;
        private readonly object _asyncState;
        private ManualResetEvent _asyncWaitHandle;
        private Exception _exception;
        private TResult _result;

        public AsyncResult(ITask<TResult> task, Action<AsyncResult<TResult>> asyncCallback, object state)
        {
            _asyncCallback = asyncCallback;
            _asyncState = state;
            _result = default(TResult);
            _completedState = StatePending;
            Task = task;
        }

        public void SetAsCompleted(TResult result, bool completedSynchronously)
        {
            _result = result;
            SetAsCompleted(null, completedSynchronously);
        }

        public void SetAsCompleted(Exception ex, bool completedSynchronously)
        {
            try
            {
                _exception = ex;

                int previousState = Interlocked.Exchange(ref _completedState, completedSynchronously ? StateCompletedSynchronously : StateCompletedAsynchronously);
                if (previousState != StatePending)
                    throw new InvalidOperationException("Result already set");

                if (_asyncWaitHandle != null)
                    _asyncWaitHandle.Set();

                if (_asyncCallback != null)
                {
                    _asyncCallback(this);
                }
            }
            catch
            {
                //do not rethrow to avoid looping
            }
        }

        public TResult EndInvoke()
        {
            if (!IsCompleted)
            {
                AsyncWaitHandle.WaitOne();
                AsyncWaitHandle.Close();
                _asyncWaitHandle = null;
            }

            if (_exception != null)
                throw _exception;

            return _result;
        }

        public ITask<TResult> Task { get; private set; }

        public object AsyncState { get { return _asyncState; } }

        public bool CompletedSynchronously { get { return _completedState == StateCompletedSynchronously; } }

        public bool IsCompleted { get { return _completedState != StatePending; } }

        public WaitHandle AsyncWaitHandle
        {
            get
            {
                if (_asyncWaitHandle == null)
                {
                    bool done = IsCompleted;
                    ManualResetEvent mre = new ManualResetEvent(done);

                    bool anotherThreadCreatedTheEvent = Interlocked.CompareExchange(ref _asyncWaitHandle, mre, null) != null;

                    if (anotherThreadCreatedTheEvent)
                    {
                        mre.Close();
                    }
                    else
                    {
                        if (!done && IsCompleted)
                        {
                            _asyncWaitHandle.Set();
                        }
                    }
                }

                return _asyncWaitHandle;
            }
        }
    }
}
