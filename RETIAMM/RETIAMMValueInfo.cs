using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.IValue;
using RETIAMM.MVVM.Bindings;
using RETIAMM.MVVM.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Controls.Primitives;

namespace RETIAMM
{
    public class RETIAMMValueInfo<TValue> : ValueInfo<TValue>
    {
        public RETIAMMValueInfo(RETIAMMViewModelBase parent, string propertyName)
            : this(parent, propertyName, null)
        {
        }

        public RETIAMMValueInfo(RETIAMMViewModelBase parent, string propertyName, Func<RETIAMMValueInfo<TValue>, IValueInfoBehavior> getBehavior)
            : base(parent, propertyName, true, vi => getBehavior != null ? getBehavior((RETIAMMValueInfo<TValue>)vi) : null)
        {
        }
    }
}
