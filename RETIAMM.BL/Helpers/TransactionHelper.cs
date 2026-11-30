using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;
using TUFramework.Logging;
using System.Diagnostics;

namespace RETIAMM.BL.Helpers
{
    public class TransactionalBehaviors
    {
        public DataProvider DataProvider { get; protected set; }
        public bool Cancel { get; set; }
        public bool IsRethrowDisabled { get; set; }

        [DebuggerStepThrough()]
        public TransactionalBehaviors(DataProvider dp)
        {
            this.DataProvider = dp;
        }
    }

    public class AfterRollbackBehaviors : TransactionalBehaviors
    {
        public new bool Cancel { get; protected set; }

        [DebuggerStepThrough()]
        public AfterRollbackBehaviors(DataProvider dp)
            : base(dp)
        {
        }
    }

    public static class TransactionHelper
    {
        [DebuggerStepThrough()]
        public static bool Transactional(Action<TransactionalBehaviors> inTransaction)
        {
            return TransactionalCore(inTransaction, null, null, false);
        }

        [DebuggerStepThrough()]
        public static bool Transactional(Action<TransactionalBehaviors> inTransaction, bool inheritTransaction)
        {
            return TransactionalCore(inTransaction, null, null, inheritTransaction);
        }

        [DebuggerStepThrough()]
        public static bool Transactional(Action<TransactionalBehaviors> inTransaction, Action<TransactionalBehaviors> afterCommit)
        {
            return TransactionalCore(inTransaction, afterCommit, null, false);
        }

        [DebuggerStepThrough()]
        public static bool Transactional(Action<TransactionalBehaviors> inTransaction, Action<TransactionalBehaviors> afterCommit, bool inheritTransaction)
        {
            return TransactionalCore(inTransaction, afterCommit, null, inheritTransaction);
        }

        [DebuggerStepThrough()]
        public static bool Transactional(Action<TransactionalBehaviors> inTransaction, Action<TransactionalBehaviors> afterCommit, Action<AfterRollbackBehaviors> afterRollback)
        {
            return TransactionalCore(inTransaction, afterCommit, afterRollback, false);
        }

        [DebuggerStepThrough()]
        public static bool Transactional(Action<TransactionalBehaviors> inTransaction, Action<TransactionalBehaviors> afterCommit, Action<AfterRollbackBehaviors> afterRollback, bool inheritTransaction)
        {
            return TransactionalCore(inTransaction, afterCommit, afterRollback, inheritTransaction);
        }

        private static bool TransactionalCore(Action<TransactionalBehaviors> inTransaction,
                                                Action<TransactionalBehaviors> afterCommit,
                                                Action<AfterRollbackBehaviors> afterRollback,
                                                bool inheritTransaction)
        {
            Action<TransactionalBehaviors, Exception> manageExceptionMessage = (behaviors, ex) =>
            {
                LoggerManager.Error("{0} DB access error executing {1}", ex, ex.Message + Environment.NewLine + ex.StackTrace, behaviors.DataProvider.LastQuery);
            };

            bool cancel = false;

            DataProvider dp = MultiDataProvider.GetActiveProvider();

            if (inTransaction != null)
            {
                TransactionalBehaviors inTransactionBehaviors = new TransactionalBehaviors(dp);

                if (!inheritTransaction)
                    dp.BeginTransaction();
                try
                {
                    inTransaction(inTransactionBehaviors);
                    cancel = inTransactionBehaviors.Cancel;
                    if (!inheritTransaction)
                    {
                        if (!cancel)
                            dp.Commit();
                        else
                            dp.Rollback();
                    }
                }
                catch (Exception ex)
                {
                    cancel = true;

                    if (!inheritTransaction)
                        dp.Rollback();

                    if (afterRollback != null)
                    {
                        AfterRollbackBehaviors afterRollbackBehaviors = new AfterRollbackBehaviors(dp);
                        try
                        {
                            afterRollback(afterRollbackBehaviors);
                        }
                        catch (Exception exAfterRollback)
                        {
                            manageExceptionMessage(afterRollbackBehaviors, exAfterRollback);
                            if (!afterRollbackBehaviors.IsRethrowDisabled)
                                throw;
                        }
                    }

                    manageExceptionMessage(inTransactionBehaviors, ex);
                    if (!inTransactionBehaviors.IsRethrowDisabled)
                        throw;
                }
            }

            if (!cancel && afterCommit != null)
            {
                TransactionalBehaviors afterCommitBehaviors = new TransactionalBehaviors(dp);
                try
                {
                    afterCommit(afterCommitBehaviors);
                    cancel = afterCommitBehaviors.Cancel;
                }
                catch (Exception ex)
                {
                    cancel = true;
                    manageExceptionMessage(afterCommitBehaviors, ex);
                    if (!afterCommitBehaviors.IsRethrowDisabled)
                        throw;
                }
            }

            return !cancel;
        }
    }
}
