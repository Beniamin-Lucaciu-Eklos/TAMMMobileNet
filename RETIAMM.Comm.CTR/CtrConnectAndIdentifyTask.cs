using RETIAMM.Comm.Ctr.Attributes;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    public class CtrConnectAndIdentifyTask : ConnectAndIdentifyDeviceTask<CtrSettings>
    {
        public CtrConnectAndIdentifyTask(PhysicalLayer physicalLayer, CtrSettings settings, IDevice device)
            : base(physicalLayer, settings, device)
        {
        }

        protected override void OnStartTask(IAsyncResult<ConnectionStatus> asyncResult)
        {
            try
            {
                Disconnect(Settings);
                Connect(Settings);

                List<CtrFieldBase> attributesToRead = new List<CtrFieldBase>();

                PDRAttribute attrPdr = new PDRAttribute(Device);
                attributesToRead.Add(attrPdr);

                CtrFieldBase srnAttribute = null;
                DeviceOperationInfo snOpeInfo = CtrOperationMapResolver.DoIt(Device.Model.Name).GetOperationInfo(DeviceOperationType.SRN_G);
                if (snOpeInfo != null)
                {
                    List<DeviceFieldInfo> srnFields = snOpeInfo.SupportedFieldsInfosBy(Device.Model);
                    if (srnFields != null && srnFields.Count > 0)
                    {
                        srnAttribute = (CtrFieldBase)(srnFields.Last()).CreateField(Device);
                        attributesToRead.Add(srnAttribute);
                    }
                }

                using (CtrReadTask tRead = new CtrReadTask(PhysicalLayer, attributesToRead.ToArray(), Settings, Device))
                {
                    ITaskResult<CtrFieldBase[]> result = tRead.ExecuteSync();

                    if (result.Outcome.Count() > 0
                        && !result.Outcome[0].HasValueException) //si valuta solo il pdr nel ctr, il srn potrebbe fallire
                    {
                        Device.MeteringPointID.SetValue(attrPdr.Value);
                        if (attrPdr.MeterInfo != null)
                        {
                            Device.DeviceID.SetValue(attrPdr.MeterInfo.CIA);
                            Device.ManufacturerID.SetValue(attrPdr.MeterInfo.CCA);
                        }

                        if (srnAttribute != null)
                            Device.SerialNumber.SetValue((string)srnAttribute.Value); //ce lo mettiamo nella sperenza il device lo ritorni                    
                    }
                    else
                        throw new NoDeviceDetectedException(result.Outcome[0].ValueException);
                }

                asyncResult.SetAsCompleted(ConnectionStatus.Connected, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Disconnect(null);
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void Connect(CtrSettings settings)
        {
            PhysicalLayer.Connect(Settings, null);
        }

        private void Disconnect(CtrSettings settings)
        {
            if (!settings.With(x => x.KeepPhysicalLayerOpened))
            {
                PhysicalLayer.Disconnect(settings);
                System.Threading.Thread.Sleep(1000);
            }
        }
    }
}
