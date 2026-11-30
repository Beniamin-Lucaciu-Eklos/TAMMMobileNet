using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Commands;
using RETIAMM.Configuration;

namespace RETIAMM.Commands
{
    public class TSMActivationCommand : ShowViewCommand<TSMActivationWindow, TSMActivationViewModel>
    {
        public TSMActivationCommand(Func<bool> fCanExecute, Action<ViewCompletedEventArgs<TSMActivationViewModel>> completed)
            : base(fCanExecute, completed)
        {
        }
    }
}
