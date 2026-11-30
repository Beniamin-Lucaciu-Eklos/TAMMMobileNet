using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.IEC21;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.IEC21.Helpers;
using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Comm.IEC21.Attributes.Metersit.General;

namespace RETIAMM.Comm.Tasks.IEC21.Metersit
{
    public class InstallationForIEC21MetersitActivityTask : DeviceActivityTaskBaseForIEC21<Exception>
    {
        public InstallationForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }


        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker(IEC21Settings.DefaultTimeout, IEC21Settings.DefaultRetries, null,
                        IEC21Settings.DefaultMetersitBaudRate, IEC21Settings.DefaultMetersitStopBits, IEC21Settings.DefaultMetersitHandshake);

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                        throw new TaskCanceledException();

                    PerformChangeDeviceStatusOperation();
                }

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<IEC21Settings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationType.PDR_S, valuesForWriting.MeteringPointID.Value != device.MeteringPointID.Value);

            PreparePendingClockOperations(device);

            PreparePendingOperation(DeviceOperationType.CHP_S, true);

            PreparePendingOperation(DeviceOperationType.APN_S, true);
            PreparePendingOperation(DeviceOperationType.PPP_S, true);
            PreparePendingOperation(DeviceOperationType.SAC_S, true);
            PreparePendingOperation(DeviceOperationType.PIN_S, true);
            valuesForWriting.LocalTime.SetValue(DateTime.Now);
            PreparePendingOperation(DeviceOperationType.APG_A, true);

            //Tutto ciò che è orario va messo dopo la set del clock sennò li calcola male il device
            PreparePendingOperation(DeviceOperationType.PS1_S, valuesForWriting.AwakeningTime1.Value != device.AwakeningTime1.Value);
            PreparePendingOperation(DeviceOperationType.CAL_S, valuesForWriting.AwakeningTime1.Value != device.AwakeningTime1.Value);
        }

        private void PreparePendingClockOperations(IDevice device)
        {
            if (device.NonMetrologicalFirmwareVersion.IsValid)
            {
                int majorFirmwareVersion = IEC21Helper.GetMajorFromMetersitFirmwareVersion(device.NonMetrologicalFirmwareVersion.Value);
                if (majorFirmwareVersion >= IEC21Helper.MajorMetersitFirmwareVersion191)
                {
                    IDeviceOperation opeDst = PreparePendingOperation(DeviceOperationType.DST_S, true);
                    opeDst.IsCritical = false;
                }
            }

            PreparePendingOperation(DeviceOperationType.CLO_S, true);
        }

        private void PerformChangeDeviceStatusOperation()
        {
            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationType.SCN_A);

            OnProgressChanged(opeSetStatus.Description, 100);

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                try
                {
                    Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                    IEC21MetersitDeviceStatusAttribute methDeviceStatus = new IEC21MetersitDeviceStatusAttribute(Activity.Device);
                    PerformOperation(opeSetStatus, methDeviceStatus);
                }
                finally
                {

                }
            }
            else
            {
                opeSetStatus.SetResultAsNotNecessary();
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
