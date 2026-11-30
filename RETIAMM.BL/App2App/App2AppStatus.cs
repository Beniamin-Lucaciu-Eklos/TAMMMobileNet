using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.App2App
{
    public class App2AppStatus
    {
        public App2AppStatus()
        {
            Result = App2AppStatusValues.Inapplicable;
        }

        public App2AppStatus(App2AppStatusValues result, string resultDescription)
        {
            Result = result;
            ResultDescription = resultDescription;
        }

        public void SetValues(App2AppStatusValues result, string resultDescription)
        {
            Result = result;
            ResultDescription = resultDescription;
        }

        public App2AppStatusValues Result { get; private set; }

        public string ResultDescription { get; private set; }

        public bool HasErrors
        {
            get
            {
                return Result != App2AppStatusValues.Inapplicable
                        && Result != App2AppStatusValues.Uncomplete
                        && Result != App2AppStatusValues.Complete;
            }
        }
    }
}