using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Commands;
using RETIAMM.Device.Communication;
using DBEnum;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Commands
{
    public class ProtocolViewCommand : ShowViewCommand<ProtocolSelectorWindow, ProtocolSelectorViewModel>
    {
        protected override ViewCompletedEventArgs<ProtocolSelectorViewModel> OnExecute(ProtocolSelectorViewModel viewModel)
        {
            ViewCompletedEventArgs<ProtocolSelectorViewModel> eViewComplete = new ViewCompletedEventArgs<ProtocolSelectorViewModel>();
            eViewComplete.ViewModel = new ProtocolSelectorViewModel(null, null);
            eViewComplete.ViewModel.Protocol.SetValue(new KVStringPair(DBEnum<PROTValues>.GetDBValue(PROTValues.DLMS), DBEnum<PROTValues>.GetDBValue(PROTValues.DLMS)));
            return eViewComplete;
        }
    }
}
