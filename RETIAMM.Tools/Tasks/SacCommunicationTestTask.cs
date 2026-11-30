using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Tools.Tasks
{
    public class SacCommunicationTestTask : TaskBase<WebServiceOutcome<MDMCollegamento[]>>
    {
        private IAMMServiceProxy _svcAMM;
        private IDeviceIdentity _identity;

        public SacCommunicationTestTask(IAMMServiceProxy svcAMM, IDeviceIdentity identity)
        {
            _svcAMM = svcAMM;
            _identity = identity;
        }

        protected override void OnStartTask(IAsyncResult<WebServiceOutcome<MDMCollegamento[]>> asyncResult)
        {
            try
            {
                if (!CanPerform("Communication With sac test in progress. Please wait...", 10))
                    throw new Common.Apm.TaskCanceledException();

                var outcome = _svcAMM.GetElencoCollegamentiOdierni(_identity, true);

                asyncResult.SetAsCompleted(outcome, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override WebServiceOutcome<MDMCollegamento[]> DefaultResult { get { return new WebServiceOutcome<MDMCollegamento[]>(DataOutcomes.OtherErrors); } }
    }
}
