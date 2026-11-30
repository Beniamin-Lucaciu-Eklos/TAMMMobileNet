using System;

namespace RETIAMM.MVVM.ModernUI.Controls
{
    public class ClosingWindowEventHandlerArgs : EventArgs
    {
        public bool Cancelled { get; set; }
    }
}