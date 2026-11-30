using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Security;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Tools.Tasks
{
    public class LoginToWebServiceTask : TaskBase<WebServiceOutcome<ILoginInfoExtended>>
    {
        private IAMMServiceProxy _svcAMM;
        private string _idn;
        private string _username;
        private string _password;

        public LoginToWebServiceTask(IAMMServiceProxy svcAMM, string idn, string username, string password)
            : base()
        {
            _svcAMM = svcAMM;
            _idn = idn;
            _username = username;
            _password = password;
        }

        protected override void OnStartTask(IAsyncResult<WebServiceOutcome<ILoginInfoExtended>> asyncResult)
        {
            try
            {
                if (!CanPerform("Login...", 10))
                    throw new Common.Apm.TaskCanceledException();

                var outcome = _svcAMM.LoginByUsernameAndPassword(_idn, _username, _password);
                _svcAMM.UserContext.Attach(outcome.Result);

                asyncResult.SetAsCompleted(outcome, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override WebServiceOutcome<ILoginInfoExtended> DefaultResult
        {
            get
            {
                return new WebServiceOutcome<ILoginInfoExtended>(DataOutcomes.OtherErrors,
                 new LoginInfoExtendedEx(_idn, _username, _password, LoginMode.ByPassword, null, null));
            }
        }
    }
}
