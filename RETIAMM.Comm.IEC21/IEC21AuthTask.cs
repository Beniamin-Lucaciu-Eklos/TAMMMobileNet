using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using TSM.IEC21;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21AuthTask : TaskBase<IEC21DeviceField>
    {
        private TSM.IEC21.Connection _iec21Connection;
        private IEC21DeviceField _attribute;

        public IEC21AuthTask(TSM.IEC21.Connection iec21Connection, IEC21DeviceField attribute)
        {
            _iec21Connection = iec21Connection;
            _attribute = attribute;
        }

        protected override void OnStartTask(IAsyncResult<IEC21DeviceField> asyncResult)
        {
            //string value = _iec21Connection.Auth("", _attribute.Device.Model.KeyC);
            asyncResult.SetAsCompleted(_attribute, false);
        }

        protected override IEC21DeviceField DefaultResult { get { return _attribute; } }
    }
}
