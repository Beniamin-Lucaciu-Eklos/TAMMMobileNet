using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Domain;
using RETIAMM.BL.Settings;
using RETIAMM.Comm.Helpers;
using TUFramework.Utilities;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Common.Security;
using RETIAMM.Contracts.Services;
using CommResources = RETIAMM.Resources.Comm.Resources;
using RETIAMM.Contracts;

namespace RETIAMM.BL.Security
{
    public class LoginTask : TaskBase<LoginOutcomesExtended>
    {
        private IAMMServiceProxy _svcAMM;
        private OPE_AMM _ammOpe;

        public LoginTask(IAMMServiceProxy svcAMM, string idn, string username, string password)
        {
            IsProgressIndeterminate = true;
            _svcAMM = svcAMM;
            _ammOpe = new OPE_AMM() { IDN = idn, USN = username, PSW = password };
        }

        protected override void OnStartTask(IAsyncResult<LoginOutcomesExtended> asyncResult)
        {
            try
            {
                _svcAMM.UserContext.Clear();

                if (!CanPerform(CommResources.StartCommunication, 20))
                    throw new TaskCanceledException();

                ILoginInfoExtended loginInfoExtended;

                if (!RETIAMMDebug.DEBUG_SKIP_ONLINE_LOGIN)
                {
                    loginInfoExtended = TryOnlineLogin(_svcAMM);
                    bool isOnlineLogin = loginInfoExtended.IsOnlineLogin;
                    bool canOfflineLogin = loginInfoExtended.Outcome == LoginOutcomesExtended.OtherErrors || loginInfoExtended.Outcome == LoginOutcomesExtended.Success;
                    if (canOfflineLogin)
                    {
                        loginInfoExtended = TryOfflineLogin(loginInfoExtended.Token, loginInfoExtended.LoginInfo.TokenDate, isOnlineLogin);
                    }
                }
                else
                {
                    loginInfoExtended = TryOfflineLogin(null, null, false);
                }

                _svcAMM.UserContext.Attach(loginInfoExtended);

                bool isLicensed = false;

                CFGNEG paramAet = CFGNEGDB.LoadBy(loginInfoExtended.LoginInfo.Idn, KnownSoftwareModules.AET);
                if (paramAet != null)
                {
                    isLicensed = paramAet.VALPARAM == CFGNEGDB.InfiniteTrialDate;
                    if (!isLicensed)
                    {
                        DateTime? dtLicense;
                        try
                        {
                            dtLicense = paramAet.VALPARAM.UnPackDateYYYYMMDD();
                        }
                        catch
                        {
                            dtLicense = null;
                        }

                        if (dtLicense != null)
                        {
                            isLicensed = dtLicense >= DateTime.Now.Date;
                        }
                    }
                }

                if (!isLicensed)
                {
                    _svcAMM.UserContext.Clear();
                    TSMActivationHelper.DeleteActivation();
                    asyncResult.SetAsCompleted(LoginOutcomesExtended.TryAndBuyExpired, false);
                }
                else
                    asyncResult.SetAsCompleted(loginInfoExtended.Outcome, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                _svcAMM.UserContext.Clear();
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private ILoginInfoExtended TryOnlineLogin(IAMMServiceProxy svcAMM)
        {
            WebServiceOutcome<ILoginInfoExtended> outcome = svcAMM.LoginByUsernameAndPassword(_ammOpe.IDN, _ammOpe.USN, _ammOpe.PSW);

            if (outcome.Result.Outcome == LoginOutcomesExtended.Success)
            {
                OPEDB.InsertOrUpdate(outcome.Result.Operator);
            }

            return outcome.Result;
        }

        private ILoginInfoExtended TryOfflineLogin(string onlineToken, string onlineTokenDate, bool isOnlineLogin)
        {
            string token = !onlineToken.IsNullOrEmpty() ? onlineToken : _ammOpe.USN;
            ILoginInfoExtended loginInfoExtended = new LoginInfoExtendedEx(_ammOpe.IDN, _ammOpe.USN, _ammOpe.PSW, LoginMode.ByPassword, onlineTokenDate, "127.0.0.1");

            string encodedPassword = Utils.EncodeToMD5(_ammOpe.PSW).ToUpperInvariant();
            OPE ope = OPEDB.SearchFor(_ammOpe.IDN, _ammOpe.USN, encodedPassword, null, null).FirstOrDefault();
            if (ope != null)
            {
                loginInfoExtended.SetAuthenticationResult(token, ope, LoginOutcomesExtended.Success, isOnlineLogin);
            }
            else
            {
                loginInfoExtended.SetAuthenticationResult(null, null, LoginOutcomesExtended.WrongCredentials, false);
            }

            return loginInfoExtended;
        }

        protected override LoginOutcomesExtended DefaultResult { get { return LoginOutcomesExtended.OtherErrors; } }
    }
}
