using DBEnum;
using RETIAMM.BL.Devices.Models;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Trace;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace RETIAMM.BL.Devices.Readings
{
    public class ReadingMeterTrace
    {
        public ReadingMeterTrace()
        {
            MeterTrace = new MeterTrace();
            Values = new List<ReadingMeterTraceValue>();
        }

        public ReadingMeterTrace(ReadingMeterTraceKind kind, MeterTrace meterTrace)
            : this()
        {
            Kind = kind;
            Initialize(meterTrace);
        }

        private void Initialize(MeterTrace meterTrace)
        {
            if (meterTrace.Valori == null)
                meterTrace.Valori = new double[24];

            MeterTrace = meterTrace;
            TraceDescription = GetTraceDescription(meterTrace);
            LocalTime = meterTrace.DataRif.ToLocalTime();

            foreach (var value in meterTrace.Valori)
            {
                Values.Add(new ReadingMeterTraceValue { MIDT = IDT, Value = value });
            }
        }

        private string GetTraceDescription(MeterTrace meterTrace)
        {
            StringBuilder sbTraceDescription = new StringBuilder();

            for (int i = 0; i < meterTrace.Valori.Length; i++)
            {
                if (i > 0)
                    sbTraceDescription.Append(" | ");
                sbTraceDescription.AppendFormat("{0}", meterTrace.Valori[i]);
            }

            var unitMeasure = GetUnitMeasure();
            string unitMeasureDescription = Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(unitMeasure);
            sbTraceDescription.AppendFormat(" ({0})", unitMeasureDescription);
            sbTraceDescription.AppendLine();

            sbTraceDescription.AppendFormat("{0}: {1} ({2})", GetTotalizerTitle(), meterTrace.ValoreTot, unitMeasureDescription);

            return sbTraceDescription.ToString();
        }

        private string GetTotalizerTitle()
        {
            switch (Kind)
            {
                case ReadingMeterTraceKind.TracePH:
                    return "Vme";

                case ReadingMeterTraceKind.TraceTH:
                    return "Qbc Max";

                case ReadingMeterTraceKind.TraceQmH:
                    return "Vm";

                case ReadingMeterTraceKind.TraceQbH:
                    return "Vb";

                default:
                    return string.Empty;
            }
        }

        private UnitMeasures GetUnitMeasure()
        {
            switch (Kind)
            {
                case ReadingMeterTraceKind.TracePH:
                    return UnitMeasures.Mc;

                case ReadingMeterTraceKind.TraceTH:
                    return UnitMeasures.SMc;

                case ReadingMeterTraceKind.TraceQmH:
                    return UnitMeasures.Mc;

                case ReadingMeterTraceKind.TraceQbH:
                    return UnitMeasures.SMc;

                default:
                    return UnitMeasures.Mc;
            }
        }

        [Load(true)]
        [IdentityColumn()]
        public long IDT { get; set; }

        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string KOP { get; set; }

        [Load(true)]
        public string IDTLL { get; set; }

        [Load(true)]
        public string PDR { get; set; }

        [Load(true)]
        public string DeviceID { get; set; }

        [Column("DeviceModelName")]
        public DeviceModelNames DeviceModelName { get; set; }

        [Load(true)]
        [StringDate(14)]
        public DateTime SDATE { set; get; }

        [Load(true)]
        [StringDate(14)]
        public DateTime EDATE { set; get; }

        [Load(true)]
        [StringDate(14)]
        public DateTime? UploadedDate { get; set; }

        [Load(true)]
        public string TraceDescription { get; set; }

        [Column("FST")]
        public ReadingMeterTraceKind Kind { get; set; }

        [Load(true)]
        [StringDate(14)]
        public DateTime LocalTime { get; set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime TimeStamp { get; set; }

        public string LocalTimeDescription
        {
            get
            {
                return LocalTime.ToString(DateTimeExtensions.DateFormatString, Thread.CurrentThread.CurrentUICulture);
            }
        }

        public MeterTrace MeterTrace { get; protected set; }

        public List<ReadingMeterTraceValue> Values { get; set; }

        public DateTime GetDisplayDateTime()
        {
            return LocalTime;
        }
    }

    public class ReadingMeterTraceValue
    {
        [Load(true)]
        [IdentityColumn()]
        public long IDT { get; set; }

        [Load(true)]
        public long MIDT { get; set; }

        [Load(true)]
        public double Value { get; set; }
    }
}
