using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Contracts.Devices.Readings.Trace;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Layers
{
    public class CtrDemoValuesStore: DemoValuesStore
    {
        private static readonly Lazy<CtrDemoValuesStore> _instance = new Lazy<CtrDemoValuesStore>(() => new CtrDemoValuesStore());

        public static CtrDemoValuesStore Instance { get { return _instance.Value; } }

        private CtrDemoValuesStore()
        {
            Initialize();
        }

        private void Initialize()
        {
            string samplePdrFromMDM = "00000000000111";
            Values.MeteringPointID.SetValue(samplePdrFromMDM);
            Values.Disco.SetValue("9996");
            Values.StartOfConventionalGasDay.SetValue(new TimeSpan(8, 00, 00));
            Values.SimPin.Value = "98765";
            Values.Apn.SetValue("apn");
            Values.Username.SetValue("user");
            Values.Password.SetValue("pass");
            Values.AwakeningTime1.SetValue(new TimeSpan(3, 0, 0));
            Values.SimTelephoneNumber.SetValue("33344556677");
            Values.SimTelephoneNumber2.SetValue("994455667788");
            Values.Client1.SetValue(new RemoteClient("+523987456"));
            Values.Client2.SetValue(new RemoteClient("5.1.1.1", "5254"));
            Values.DaylightSavingsEnabled.SetValue(true);
            Values.Status.SetValue(DeviceStatus.Normal);

            Values.SACCommunicationEnabled.SetValue(true);

            Values.TimeZone.SetValue(Contracts.KnownTimeZoneValues.GMTStandardTime);

            Values.FirmwareImagePathFileName.SetValue(@"C:\TEMP\Terranova\FW05_VER.1.0.45_G25M_CHK83BF.BIN");
            Values.FirmwareVersion.SetValue("1.56");

            BatteryChangeSettings permissions = new BatteryChangeSettings();
            permissions.Add(Batteries.M1, new BatteryInfo(true));
            permissions.Add(Batteries.M2, new BatteryInfo(true));
            permissions.Add(Batteries.M3, new BatteryInfo(true));
            permissions.Add(Batteries.M4, new BatteryInfo(true));
            permissions.Add(Batteries.First, new BatteryInfo(true));
            permissions.Add(Batteries.Second, new BatteryInfo(true));
            permissions.OperationDurationTotalMinutes = 20;
            Values.BatteryChangeSettings.SetValue(permissions);

            /*
            Activity.Device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags());

            if (toggleSampleValues)
            {
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.PowerMainPowerOutage, true);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.NoConnectionWithConverter, true);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, true);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MisalignedClock, true);
            }
            else
            {
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MeasurementAlgorithmInError, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.OverOrReverseFlow, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MemoryError, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.TamperingDetected, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ValveError, false);

                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.PowerMainPowerOutage, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.NoConnectionWithConverter, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MisalignedClock, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ConverterAlarm, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.TempOutOfRange, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.PressureOutOfRange, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.FlowOutOfRange, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ValveErrorClosing, false);
                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ValveErrorOpening, false);
            }          
         
           Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_G);
            //Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_R);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_S);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_A);
            */

            Values.VM.SetValue(10);
            Values.VB.SetValue(399);
            Values.VME.SetValue(0);

            Values.IsDiagnosticsToBeReset.SetValue(true);
            Values.IsMetrologicalLogToBeReset.SetValue(true);
            Values.IsEventLogToBeReset.SetValue(false);
            Values.IsNotEnrolledListToBeReset.SetValue(false);
            Values.IsEnrolledListToBeReset.SetValue(false);
            Values.IsWhiteListToBeReset.SetValue(false);

            Values.PulseWeightVM.SetValue(20.20f);
            Values.AssociatedMeterSize.SetValue(Calibro.G2500);
            Values.CO2CTR.SetValue(9000);
            Values.H2CTR.SetValue(100);
            Values.PCSCTR.SetValue(0);
            Values.DGasCTR.SetValue(1);
        }

        public override void AcknowledgeReading(IDeviceValues valuesForReading)
        {
            Values.Model.GetValuesFrom(valuesForReading.Model);

            valuesForReading.MeteringPointID.GetValuesFrom(Values.MeteringPointID);
            valuesForReading.Disco.GetValuesFrom(Values.Disco);
            valuesForReading.StartOfConventionalGasDay.GetValuesFrom(Values.StartOfConventionalGasDay);
            valuesForReading.SimPin.GetValuesFrom(Values.SimPin);
            valuesForReading.Apn.GetValuesFrom(Values.Apn);
            valuesForReading.Username.GetValuesFrom(Values.Username);
            valuesForReading.Password.GetValuesFrom(Values.Password);
            valuesForReading.AwakeningTime1.GetValuesFrom(Values.AwakeningTime1);
            valuesForReading.SimTelephoneNumber.GetValuesFrom(Values.SimTelephoneNumber);
            valuesForReading.SimTelephoneNumber2.GetValuesFrom(Values.SimTelephoneNumber2);
            valuesForReading.Client1.GetValuesFrom(Values.Client1);
            valuesForReading.Client2.GetValuesFrom(Values.Client2);
            valuesForReading.DaylightSavingsEnabled.GetValuesFrom(Values.DaylightSavingsEnabled);
            valuesForReading.Status.GetValuesFrom(Values.Status);

            valuesForReading.SACCommunicationEnabled.GetValuesFrom(Values.SACCommunicationEnabled);

            valuesForReading.TimeZone.GetValuesFrom(Values.TimeZone);

            valuesForReading.FirmwareImagePathFileName.GetValuesFrom(Values.FirmwareImagePathFileName);
            valuesForReading.FirmwareVersion.GetValuesFrom(Values.FirmwareVersion);

            valuesForReading.BatteryChangeSettings.GetValuesFrom(Values.BatteryChangeSettings);

            valuesForReading.VM.GetValuesFrom(Values.VM);
            valuesForReading.VB.GetValuesFrom(Values.VB);
            valuesForReading.VME.GetValuesFrom(Values.VME);

            valuesForReading.IsDiagnosticsToBeReset.SetValue(Values.IsDiagnosticsToBeReset.Value);
            valuesForReading.IsMetrologicalLogToBeReset.SetValue(Values.IsMetrologicalLogToBeReset.Value);
            valuesForReading.IsEventLogToBeReset.SetValue(Values.IsEventLogToBeReset.Value);
            valuesForReading.IsNotEnrolledListToBeReset.SetValue(Values.IsNotEnrolledListToBeReset.Value);
            valuesForReading.IsEnrolledListToBeReset.SetValue(Values.IsEnrolledListToBeReset.Value);
            valuesForReading.IsWhiteListToBeReset.SetValue(Values.IsWhiteListToBeReset.Value);

            valuesForReading.PulseWeightVM.SetValue(Values.PulseWeightVM.Value, Values.PulseWeightVM.ValueException);
            valuesForReading.AssociatedMeterSize.SetValue(Values.AssociatedMeterSize.Value, Values.AssociatedMeterSize.ValueException);
            valuesForReading.CO2CTR.SetValue(Values.CO2CTR.Value, Values.CO2CTR.ValueException);
            valuesForReading.H2CTR.SetValue(Values.H2CTR.Value, Values.H2CTR.ValueException);
            valuesForReading.PCSCTR.SetValue(Values.PCSCTR.Value, Values.PCSCTR.ValueException);
            valuesForReading.DGasCTR.SetValue(Values.DGasCTR.Value, Values.DGasCTR.ValueException);
        }

        public void AcknowledgeReadingHistoricalData(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            Values.IsMetrologicalLogToBeDownloaded.SetValue(valuesForWriting.IsMetrologicalLogToBeDownloaded.Value);
            Values.IsEventLogToBeDownloaded.SetValue(valuesForWriting.IsEventLogToBeDownloaded.Value);
            Values.IsDailyLoadProfileToBeDownloaded.SetValue(valuesForWriting.IsDailyLoadProfileToBeDownloaded.Value);
            Values.IsTraceHourPressureToBeDownloaded.SetValue(valuesForWriting.IsTraceHourPressureToBeDownloaded.Value);
            Values.IsTraceHourTempToBeDownloaded.SetValue(valuesForWriting.IsTraceHourTempToBeDownloaded.Value);
            Values.IsTraceHourNonConvertedFlowToBeDownloaded.SetValue(valuesForWriting.IsTraceHourNonConvertedFlowToBeDownloaded.Value);
            Values.IsTraceHourConvertedFlowToBeDownloaded.SetValue(valuesForWriting.IsTraceHourConvertedFlowToBeDownloaded.Value);

            if (Values.IsMetrologicalLogToBeDownloaded.Value)
            {
                var ctrMetrologicalEvents = new CtrDownloadedMeterEvents(DateTime.Now, new List<MeterEvent>
                {
                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-1).AddMinutes(1).AddSeconds(23), HexEvento = "30"},
                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-4).AddMinutes(3).AddSeconds(15), HexEvento = "31" },
                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-6).AddMinutes(5).AddSeconds(3), HexEvento = "32"},
                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-7).AddMinutes(7).AddSeconds(41), HexEvento = "34"},
                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-8).AddMinutes(9).AddSeconds(37), HexEvento = "80" },
                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-2).AddMinutes(11).AddSeconds(54), HexEvento = "81"},
                });

                Values.CtrMetrologicalEvents.SetValue(ctrMetrologicalEvents);
            }
            else
                Values.CtrMetrologicalEvents.SetValue(new CtrDownloadedMeterEvents(DateTime.Today, new List<MeterEvent>()));

            valuesForReading.CtrMetrologicalEvents.SetValue(Values.CtrMetrologicalEvents.Value);

            var emptyDownloadMeterTrace = new DownloadedMeterTrace(DateTime.Now, new List<MeterTrace>());

            if (Values.IsTraceHourPressureToBeDownloaded.Value)
            {
                DownloadedMeterTrace phMeterTrace = new DownloadedMeterTrace(DateTime.Now, new List<MeterTrace>
                {
                    new MeterTrace { DataRif = DateTime.Now.AddDays(5), UnitMeasure = Contracts.UnitMeasures.SMc },
                    new MeterTrace() { DataRif = DateTime.Now.AddDays(2), Valori = new double[3] { 5,3,7 } , UnitMeasure = Contracts.UnitMeasures.SMc},
                    new MeterTrace() { DataRif = DateTime.Now.AddDays(3), UnitMeasure = Contracts.UnitMeasures.SMc},
                    new MeterTrace() { DataRif = DateTime.Now.AddDays(4), UnitMeasure = Contracts.UnitMeasures.SMc},
                    new MeterTrace() { DataRif = DateTime.Now.AddDays(1), UnitMeasure = Contracts.UnitMeasures.SMc},
                });

                Values.TracePH.SetValue(phMeterTrace);
            }
            else
                Values.TracePH.SetValue(emptyDownloadMeterTrace);

            valuesForReading.TracePH.SetValue(Values.TracePH.Value);

            if (Values.IsTraceHourTempToBeDownloaded.Value)
            {
                DownloadedMeterTrace thMeterTrace = new DownloadedMeterTrace(DateTime.Now.AddDays(10), new List<MeterTrace>
                {
                    new MeterTrace(){ DataRif = DateTime.Now.AddDays(2),Valori = new double[3] { 11,20,8 }, UnitMeasure = Contracts.UnitMeasures.SMc },
                    new MeterTrace(){ DataRif = DateTime.Now.AddDays(4), Valori = new double[3] { 5,3,7 } , UnitMeasure = Contracts.UnitMeasures.SMc},
                    new MeterTrace() { DataRif = DateTime.Now.AddDays(5), UnitMeasure = Contracts.UnitMeasures.SMc},
                    new MeterTrace(){DataRif = DateTime.Now.AddDays(7), Valori = new double[5] { 5,2,3,5,2 }, UnitMeasure = Contracts.UnitMeasures.SMc },
                });

                Values.TraceTH.SetValue(thMeterTrace);
            }
            else
                Values.TraceTH.SetValue(emptyDownloadMeterTrace);

            valuesForReading.TraceTH.SetValue(Values.TraceTH.Value);

            if (Values.IsTraceHourNonConvertedFlowToBeDownloaded.Value)
                Values.TraceQmH.SetValue(new DownloadedMeterTrace(DateTime.Now.AddDays(2), new List<MeterTrace> { new MeterTrace() }));
            else
                Values.TraceQmH.SetValue(emptyDownloadMeterTrace);

            valuesForReading.TraceQmH.SetValue(Values.TraceQmH.Value);

            if (Values.IsTraceHourConvertedFlowToBeDownloaded.Value)
            {
                Values.TraceQbH.SetValue(new DownloadedMeterTrace(DateTime.Now.AddDays(-2), new List<MeterTrace>
                {
                    new MeterTrace { DataRif = DateTime.Now.AddDays(1), Valori = new double[5] { 15,13,07,10,25 } , UnitMeasure = Contracts.UnitMeasures.SMc},
                    new MeterTrace { DataRif = DateTime.Now.AddDays(2), Valori = new double[5] { 1,2,3,8,9 } , UnitMeasure = Contracts.UnitMeasures.SMc}
                }));
            }
            else
                Values.TraceQbH.SetValue(emptyDownloadMeterTrace);

            valuesForReading.TraceQbH.SetValue(Values.TraceQbH.Value);
        }

        public override void AcknowledgeWriting(IDeviceValues valuesForWriting)
        {
            Values.MeteringPointID.GetValuesFrom(valuesForWriting.MeteringPointID);
            Values.Disco.GetValuesFrom(valuesForWriting.Disco);
            Values.StartOfConventionalGasDay.GetValuesFrom(valuesForWriting.StartOfConventionalGasDay);
            Values.SimPin.GetValuesFrom(valuesForWriting.SimPin);
            Values.Apn.GetValuesFrom(valuesForWriting.Apn);
            Values.Username.GetValuesFrom(valuesForWriting.Username);
            Values.Password.GetValuesFrom(valuesForWriting.Password);
            Values.AwakeningTime1.GetValuesFrom(valuesForWriting.AwakeningTime1);
            Values.SimTelephoneNumber.GetValuesFrom(valuesForWriting.SimTelephoneNumber);
            Values.SimTelephoneNumber2.GetValuesFrom(valuesForWriting.SimTelephoneNumber2);
            Values.Client1.GetValuesFrom(valuesForWriting.Client1);
            Values.Client2.GetValuesFrom(valuesForWriting.Client2);
            Values.DaylightSavingsEnabled.GetValuesFrom(valuesForWriting.DaylightSavingsEnabled);
            Values.Status.GetValuesFrom(valuesForWriting.Status);

            Values.SACCommunicationEnabled.GetValuesFrom(valuesForWriting.SACCommunicationEnabled);

            Values.TimeZone.GetValuesFrom(valuesForWriting.TimeZone);

            Values.FirmwareImagePathFileName.GetValuesFrom(valuesForWriting.FirmwareImagePathFileName);
            Values.FirmwareVersion.GetValuesFrom(valuesForWriting.FirmwareVersion);

            Values.BatteryChangeSettings.GetValuesFrom(valuesForWriting.BatteryChangeSettings);

            Values.VM.GetValuesFrom(valuesForWriting.VM);
            Values.VB.GetValuesFrom(valuesForWriting.VB);
            Values.VME.GetValuesFrom(valuesForWriting.VME);

            Values.IsDiagnosticsToBeReset.SetValue(valuesForWriting.IsDiagnosticsToBeReset.Value);
            Values.IsMetrologicalLogToBeReset.SetValue(valuesForWriting.IsMetrologicalLogToBeReset.Value);
            Values.IsEventLogToBeReset.SetValue(valuesForWriting.IsEventLogToBeReset.Value);
            Values.IsNotEnrolledListToBeReset.SetValue(valuesForWriting.IsNotEnrolledListToBeReset.Value);
            Values.IsEnrolledListToBeReset.SetValue(valuesForWriting.IsEnrolledListToBeReset.Value);
            Values.IsWhiteListToBeReset.SetValue(valuesForWriting.IsWhiteListToBeReset.Value);
     
            Values.PulseWeightVM.SetValue(valuesForWriting.PulseWeightVM.Value, valuesForWriting.PulseWeightVM.ValueException);
            Values.AssociatedMeterSize.SetValue(valuesForWriting.AssociatedMeterSize.Value, valuesForWriting.AssociatedMeterSize.ValueException);
            Values.CO2CTR.SetValue(valuesForWriting.CO2CTR.Value, valuesForWriting.CO2CTR.ValueException);
            Values.H2CTR.SetValue(valuesForWriting.H2CTR.Value, valuesForWriting.H2CTR.ValueException);
            Values.PCSCTR.SetValue(valuesForWriting.PCSCTR.Value, valuesForWriting.PCSCTR.ValueException);
            Values.DGasCTR.SetValue(valuesForWriting.DGasCTR.Value, valuesForWriting.DGasCTR.ValueException);
   }
    }
}
