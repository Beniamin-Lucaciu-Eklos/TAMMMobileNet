using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Enigma;
using RETIAMM.Contracts.WorkOrder;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Comm.Enigma.Types;
using RETIAMM.Common.Devices;

namespace RETIAMM.Comm.Tasks.Enigma
{
    public class InstallationForEnigmaActivityTask : DeviceActivityTaskBaseForEnigma<Exception>
    {
        public InstallationForEnigmaActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                _structuresExecution.Clear();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker();

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<EnigmaSettings>());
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
            IEnigmaDeviceValues enigmaForReading = Activity.Device.Enigma;
            IEnigmaDeviceValues enigmaForWriting = valuesForWriting.Enigma;
            IDevice device = Activity.Device;

            if (!enigmaForReading.RawReadAnagraficaDispositivo.IsValid)
                throw new UnableToWriteDeviceWhenNotCorrectlyReadException();

            PreparePendingOperation(DeviceOperationType.K60_S, enigmaForWriting.AuthorityCode.Value != device.Enigma.AuthorityCode.Value
                                        || enigmaForWriting.Disco.Value != device.Enigma.Disco.Value
                                        || enigmaForWriting.GeoPosition != device.Enigma.GeoPosition
                                        || enigmaForWriting.CustomerCode.Value != device.Enigma.CustomerCode.Value);

            PreparePendingOperation(DeviceOperationType.K76_S, enigmaForWriting.PrimaryDataClientNumber.Value != device.Enigma.PrimaryDataClientNumber.Value
                                        || enigmaForWriting.SMSMainClientNumber.Value != device.Enigma.SMSMainClientNumber.Value
                                        || enigmaForWriting.SMSPostcardsClientNumber.Value != device.Enigma.SMSPostcardsClientNumber.Value
                                        || enigmaForWriting.SMSAlarmsClientNumber.Value != device.Enigma.SMSAlarmsClientNumber.Value);

            PreparePendingOperation(DeviceOperationType.K75_S, enigmaForWriting.PrimaryGprsAddress.Value != device.Enigma.PrimaryGprsAddress.Value
                                                               || valuesForWriting.Apn.Value != device.Apn.Value
                                                               || valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);


            PreparePendingOperationsFor0x77Structure();
            PreparePendingOperationsForChannels();
        }

        private void PreparePendingOperationsForChannels()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IEnigmaDeviceValues enigmaForReading = Activity.Device.Enigma;
            IEnigmaDeviceValues enigmaForWriting = valuesForWriting.Enigma;

            if (!enigmaForReading.Channel1Configuration.IsValid
                && !enigmaForReading.Channel2Configuration.IsValid
                && !enigmaForReading.Channel3Configuration.IsValid
                && !enigmaForReading.Channel4Configuration.IsValid
                && !enigmaForReading.Channel5Configuration.IsValid
                && !enigmaForReading.Channel6Configuration.IsValid
                && !enigmaForReading.Channel7Configuration.IsValid
                && !enigmaForReading.Channel8Configuration.IsValid
                && !enigmaForReading.Channel9Configuration.IsValid
                && !enigmaForReading.Channel10Configuration.IsValid
                && !enigmaForReading.Channel11Configuration.IsValid
                && !enigmaForReading.Channel12Configuration.IsValid)
                throw new UnableToWriteDeviceWhenNotCorrectlyReadException();

            if (enigmaForWriting.Channel1Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K63_S, enigmaForWriting.Channel1Configuration.Value != enigmaForReading.Channel1Configuration.Value);

            if (enigmaForWriting.Channel2Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K64_S, enigmaForWriting.Channel2Configuration.Value != enigmaForReading.Channel2Configuration.Value);

            if (enigmaForWriting.Channel3Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K65_S, enigmaForWriting.Channel3Configuration.Value != enigmaForReading.Channel3Configuration.Value);

            if (enigmaForWriting.Channel4Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K66_S, enigmaForWriting.Channel4Configuration.Value != enigmaForReading.Channel4Configuration.Value);

            if (enigmaForWriting.Channel5Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K67_S, enigmaForWriting.Channel5Configuration.Value != enigmaForReading.Channel5Configuration.Value);

            if (enigmaForWriting.Channel6Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K68_S, enigmaForWriting.Channel6Configuration.Value != enigmaForReading.Channel6Configuration.Value);

            if (enigmaForWriting.Channel7Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K69_S, enigmaForWriting.Channel7Configuration.Value != enigmaForReading.Channel7Configuration.Value);

            if (enigmaForWriting.Channel8Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K6A_S, enigmaForWriting.Channel8Configuration.Value != enigmaForReading.Channel8Configuration.Value);

            if (enigmaForWriting.Channel9Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K6B_S, enigmaForWriting.Channel9Configuration.Value != enigmaForReading.Channel9Configuration.Value);

            if (enigmaForWriting.Channel10Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K6C_S, enigmaForWriting.Channel10Configuration.Value != enigmaForReading.Channel10Configuration.Value);

            if (enigmaForWriting.Channel11Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K6D_S, enigmaForWriting.Channel11Configuration.Value != enigmaForReading.Channel11Configuration.Value);

            if (enigmaForWriting.Channel12Configuration.IsValid)
                PreparePendingOperation(DeviceOperationType.K6E_S, enigmaForWriting.Channel12Configuration.Value != enigmaForReading.Channel12Configuration.Value);
        }

        private void PreparePendingOperationsFor0x77Structure()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IEnigmaDeviceValues enigmaForReading = Activity.Device.Enigma;
            IEnigmaDeviceValues enigmaForWriting = valuesForWriting.Enigma;
            IDevice device = Activity.Device;

            if (!enigmaForReading.RawReadModemConfiguration.IsValid)
                throw new UnableToWriteDeviceWhenNotCorrectlyReadException();


            enigmaForWriting.IsResetModemPowerOnCurrentCount.SetValue(true);

            PreparePendingOperation(DeviceOperationType.K77_S, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
