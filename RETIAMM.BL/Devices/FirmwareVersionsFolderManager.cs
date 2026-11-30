using RETIAMM.BL.LocalStore;
using RETIAMM.BL.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices
{
    public class FirmwareVersionsFolderManager : LocalStoreManager
    {
        public FirmwareVersionsFolderManager()
            : base(RETIAMMSettings.Instance.FirmwarePath)
        {
        }
    }
}