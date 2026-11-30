using RETIAMM.Common;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models
{
    internal class FiorentiniExplorerMiniEVCDDeviceModel : FiorentiniExplorerMiniDLDeviceModel
    {
        public FiorentiniExplorerMiniEVCDDeviceModel() : base()
        {
            Name = DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD;
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.MINIEVCD));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.SIGILLO_HW_TASTO_PROG_FIORENTINI_EXPLORER_MINI));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.PULSE_WEIGHT_VM));
            _supportedParams.Add(ModelParam.MINIEVCD);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_MINIEVCD);
            _supportedActivityCauses.Add(DeviceActivityCauses.VolumesAlignment);
        }

    }
}