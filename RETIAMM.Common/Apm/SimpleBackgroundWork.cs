using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Common.Apm
{
    public class SimpleBackgroundWork
    {
        private Action _doWork;
        private int _abortAfterMsecs;

        public SimpleBackgroundWork(Action doWork, int abortAfterMsecs)
        {
            _doWork = doWork;
            _abortAfterMsecs = abortAfterMsecs;
        }

        public void Execute()
        {
            ExecutedWithoutErrors = false;
            ManualResetEvent mreEnded = new ManualResetEvent(false);

            Thread th = this.CreateLocalizedBackgroundThread(() =>
            {
                try
                {
                    _doWork();
                    ExecutedWithoutErrors = true;
                }
                catch (ThreadAbortException)
                {
                    //intentionally empty
                }
                catch (Exception)
                {
                    //intentionally not rethrown
                }
                finally
                {
                    mreEnded.Set();
                }
            }, ToString());

            th.Start();

            if (!mreEnded.WaitOne(_abortAfterMsecs))
                th.Abort();

            mreEnded.WaitOne();
        }

        public bool ExecutedWithoutErrors { get; private set; }
    }
}
