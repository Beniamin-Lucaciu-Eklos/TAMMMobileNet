using RETIAMM.Common.Apm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.Contracts.Comm;

namespace RETIAMM.BL.IO
{
    public class EnumerateSerialPortsTask : TaskBase<List<ISerialPortInfo>>
    {
        protected override void OnStartTask(IAsyncResult<List<ISerialPortInfo>> asyncResult)
        {
            try
            {
                if (!CanPerform(Resources.ResourcesHelper.FindResourceString("EnumeratingCommPorts"), 10))
                    throw new TaskCanceledException();

                var serialPortInfos = SerialPortsDiscover.DoIt(true);

                asyncResult.SetAsCompleted(serialPortInfos, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override List<ISerialPortInfo> DefaultResult
        {
            get { return new List<ISerialPortInfo>(); }
        }
    }
}
