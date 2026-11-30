using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.App2App
{
    public enum App2AppStatusValues
    {
        Inapplicable = -1,
        Uncomplete = 0,
        Complete = 1,
        InvalidIntegrationCode = 2,
        LoginFailed = 3,
        MissingLicence = 4,
        FatalError = 5,
        WrongXmlFileOrParameters = 6,
    }
}
