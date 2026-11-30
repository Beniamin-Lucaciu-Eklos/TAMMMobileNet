using RETIAMM.Comm.IEC21.Attributes.Metersit.Firmware;
using RETIAMM.Comm.IEC21.Attributes.Metersit.General;
using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21ConnectAndIdentifyTask : ConnectAndIdentifyDeviceTask<IEC21Settings>
    {
        private IEC21Layer _iec21Layer;

        public IEC21ConnectAndIdentifyTask(PhysicalLayer physicalLayer, IEC21Layer iec21Layer, IEC21Settings settings, IDevice device)
            : base(physicalLayer, settings, device)
        {
            _iec21Layer = iec21Layer;
        }

        protected override void OnStartTask(IAsyncResult<ConnectionStatus> asyncResult)
        {
            try
            {
                Disconnect(Settings);
                PhysicalLayer.Connect(Settings, null);

                Connect(Settings, PhysicalLayer);

                List<IEC21DeviceField> attributesToRead = new List<IEC21DeviceField>();

                IEC21MetersitSRNAttribute attrSerialNumber = new IEC21MetersitSRNAttribute(Device);
                attributesToRead.Add(attrSerialNumber);

                IEC21MetersitFirmwareMetrologicalVersionAttribute attrMetrologicalFW = new IEC21MetersitFirmwareMetrologicalVersionAttribute(Device);
                attributesToRead.Add(attrMetrologicalFW);

                IEC21MetersitFirmwareNonMetrologicalVersionAttribute attrNonMetrologicalFW = new IEC21MetersitFirmwareNonMetrologicalVersionAttribute(Device);
                attributesToRead.Add(attrNonMetrologicalFW);

                using (IEC21ReadTask tRead = new IEC21ReadTask(_iec21Layer.Connection, attributesToRead.ToArray()))
                {
                    ITaskResult<IEC21DeviceField[]> result = tRead.ExecuteSync();

                    if (result.Exception != null)
                        throw new NoDeviceDetectedException(result.Exception);

                    if (result.Outcome[0].HasValueException) //si valuta solo il srn, il fw potrebbe fallire?
                        throw new NoDeviceDetectedException(result.Outcome[0].ValueException);
                }

                Device.SerialNumber.SetValue(attrSerialNumber.Value);
                Device.MetrologicalFirmwareVersion.SetValue(attrMetrologicalFW.Value);
                Device.NonMetrologicalFirmwareVersion.SetValue(attrNonMetrologicalFW.Value);

                asyncResult.SetAsCompleted(ConnectionStatus.Connected, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Disconnect(Settings);
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void Connect(IEC21Settings settings, ILowerLayer lowerLayer)
        {
            try
            {
                _iec21Layer.Connect(settings, lowerLayer);
            }
            catch (TSMStabilizedException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (TimeoutException ex)
            {
                throw new NoDeviceDetectedException(ex);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void Disconnect(IEC21Settings settings)
        {
            _iec21Layer.Disconnect(settings);
            PhysicalLayer.Disconnect(settings);
        }
    }
}