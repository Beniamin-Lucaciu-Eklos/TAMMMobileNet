using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.MVVM.Wizard
{
    public class WizardStep<TExecutionController> : ValueInfoNotifierBase, IProvideViewType where TExecutionController : IDeviceActivityPerformer
    {
        private bool _relevant = true;

        public WizardStep()
            : base(null)
        {
        }

        public bool Relevant
        {
            get
            {
                return _relevant;
            }
            set
            {
                if (_relevant != value)
                {
                    _relevant = value;
                    OnPropertyChanged(() => Relevant);
                }
            }
        }

        public WizardStepViewModelBase<TExecutionController> ViewModel { get; set; }

        public Type ViewType { get; set; }
    }
}