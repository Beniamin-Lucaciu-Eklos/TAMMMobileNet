using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public interface IBehavior
    {
        bool IsApplicable();

        void Attach();

        void Detach();

        void Update();
    }
}
