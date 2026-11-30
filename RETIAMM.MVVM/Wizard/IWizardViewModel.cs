using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace RETIAMM.MVVM.Wizard
{
    public interface IWizardViewModel
    {
        ICommand MoveNextCommand { get; }
        ICommand MovePreviousCommand { get; }
        ICommand FinishWizardCommand { get; }
        bool IsOnLastStep { get; }
    }
}
