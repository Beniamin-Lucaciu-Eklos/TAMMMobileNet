using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Devices;
using RETIAMM.Common.Extensions;
using System.IO;
using RETIAMM.Common;
using RETIAMM.BL.Settings;
using RETIAMM.Contracts.Devices;
using RETIAMM.BL.LocalStore;

namespace RETIAMM.BL.Import
{
    public class ConfigurationImportFolderManager : LocalStoreManager
    {
        public ConfigurationImportFolderManager()
            : base(RETIAMMSettings.Instance.ImportPath)
        {
        }
    }
}
