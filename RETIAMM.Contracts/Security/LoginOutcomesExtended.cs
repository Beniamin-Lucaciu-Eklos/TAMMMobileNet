using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Security
{
    public enum LoginOutcomesExtended
    {
        Success,
        SuccessAndMustChangePassword,
        WrongCredentials,
        WrongLoginInfo,
        AccessDenied,
        PasswordExpired,
        OtherErrors,
        TryAndBuyExpired,
    }
}
