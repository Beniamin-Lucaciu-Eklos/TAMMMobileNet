using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Tools.Tasks
{
    public class DownloadDeviceKeysFromServerTask : TaskBase<WebServiceOutcome<MDMSecurityKeys>>
    {
        private IAMMServiceProxy _svcAMM;
        private IDeviceIdentity _identity;

        public DownloadDeviceKeysFromServerTask(IAMMServiceProxy svcAMM, IDeviceIdentity identity)
        {
            _svcAMM = svcAMM;
            _identity = identity;
        }

        protected override void OnStartTask(IAsyncResult<WebServiceOutcome<MDMSecurityKeys>> asyncResult)
        {
            try
            {
                if (!CanPerform("Downloading keys...", 10))
                    throw new Common.Apm.TaskCanceledException();

                var outcome = _svcAMM.GetSecurityKeys(_identity);

                asyncResult.SetAsCompleted(outcome, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override WebServiceOutcome<MDMSecurityKeys> DefaultResult { get { return new WebServiceOutcome<MDMSecurityKeys>(DataOutcomes.OtherErrors); } }
    }
}
