using RETIAMM.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Interactivity;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public abstract class BehaviorBase<T> : Behavior<T> where T : DependencyObject
    {
        public bool MaskedChanges { get; protected set; }

        [DebuggerStepThrough]
        public IDisposable MaskChanges()
        {
            bool oldValue = MaskedChanges;
            MaskedChanges = true;
            return new WhenDoneAction(() => MaskedChanges = oldValue);
        }
    
    }
}
