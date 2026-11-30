using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace RETIAMM.MVVM.Views
{
    public class CloseViewRequestEventArgs : EventArgs
    {
        public CloseViewRequestEventArgs(CloseViewResult result)
        {
            this.Result = result;
        }

        public CloseViewResult Result { get; private set; }

        public bool Cancel { get; set; }
    }
}
