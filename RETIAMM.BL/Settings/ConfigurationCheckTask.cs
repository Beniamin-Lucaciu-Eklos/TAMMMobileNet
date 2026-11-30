using RETIAMM.BL.Settings;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = RETIAMM.Resources.Comm.Resources;

namespace RETIAMM.BL.Security
{
    public class ConfigurationCheckTask : TaskBase<ConfigurationCheckResult>
    {
        private ConfigurationCheckMode _checkMode;

        public ConfigurationCheckTask(ConfigurationCheckMode checkMode)
        {
            IsProgressIndeterminate = true;

            _checkMode = checkMode;
        }

        protected override void OnStartTask(IAsyncResult<ConfigurationCheckResult> asyncResult)
        {
            ConfigurationCheckResult result;
            try
            {
                if (!CanPerform(CommResources.StartCommunication, 20))
                    throw new TaskCanceledException();

                ConfigurationChecker checker = new ConfigurationChecker();
                result = checker.DoIt(_checkMode);

                asyncResult.SetAsCompleted(result, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                result = new ConfigurationCheckResult(ConfigurationCheckStatus.MissingConfiguration);
                result.ErrorMessage = ex.Message;
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override ConfigurationCheckResult DefaultResult { get { return new ConfigurationCheckResult(ConfigurationCheckStatus.MissingConfiguration); } }
    }
}