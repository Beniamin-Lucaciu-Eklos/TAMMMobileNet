using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Helpers
{
    public static class JanzHelper
    {

        public static DLMS.TypedValue ClockTypedValueForSelectiveAccess = DLMS.TypedValue.CreateStruct(
                                                           DLMS.TypedValue.CreateSimple((ushort)8),
                                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)0, (byte)0, (byte)255 }),
                                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                                            DLMS.TypedValue.CreateSimple((ushort)0));


        public static DLMS.TypedValue BuildClockOctetString(DateTime date)
        {
            DLMS.DateTime dlmsDate = new DLMS.DateTime(date);

            return TSM.DLMS.TypedValue.CreateOctectString((byte)(dlmsDate.Year >> 8),
                                                                (byte)(dlmsDate.Year & 0xff),
                                                                (byte)dlmsDate.Month,
                                                                dlmsDate.DayOfMonth,
                                                                DLMS.DateTime.FieldNotSpecified,//DayOfWeek
                                                                dlmsDate.Hour,
                                                                dlmsDate.Minute,
                                                                dlmsDate.Second,
                                                                DLMS.DateTime.FieldNotSpecified,//Hundredths
                                                                DLMS.DateTime.FieldNotSpecified,//Deviation
                                                                DLMS.DateTime.FieldNotSpecified,//Deviation
                                                                DLMS.DateTime.FieldNotSpecified);//Status
        }


        public static void ApplyConversionIfNeeded(this DeviceReadingSample sample)
        {
            if (sample == null)
                return;

            switch (sample.UnitMeasure)
            {
                case UnitMeasures.Wh:
                    {
                        sample.Value = sample.Value / 1000;
                        sample.UnitMeasure = UnitMeasures.kWh;
                    }
                    break;

                case UnitMeasures.Varh:
                    {
                        sample.Value = sample.Value / 1000;
                        sample.UnitMeasure = UnitMeasures.kVarh;
                    }
                    break;

                case UnitMeasures.W:
                    {
                        sample.Value = sample.Value / 1000;
                        sample.UnitMeasure = UnitMeasures.kW;
                    }
                    break;
                case UnitMeasures.Var:
                    {
                        sample.Value = sample.Value / 1000;
                        sample.UnitMeasure = UnitMeasures.kVar;
                    }
                    break;
            }
        }

        public static void ApplyConversionIfNeeded(this IDeviceValue<double> value)
        {
            if (value == null || !value.IsValid)
                return;

            switch (value.UnitMeasure)
            {
                case UnitMeasures.Wh:
                    {
                        value.Value = value.Value / 1000;
                        value.UnitMeasure = UnitMeasures.kWh;
                    }
                    break;

                case UnitMeasures.Varh:
                    {
                        value.Value = value.Value / 1000;
                        value.UnitMeasure = UnitMeasures.kVarh;
                    }
                    break;

                case UnitMeasures.W:
                    {
                        value.Value = value.Value / 1000;
                        value.UnitMeasure = UnitMeasures.kW;
                    }
                    break;
                case UnitMeasures.Var:
                    {
                        value.Value = value.Value / 1000;
                        value.UnitMeasure = UnitMeasures.kVar;
                    }
                    break;
            }
        }

        public static LoadProfileStatusFlags ParseAMRProfileStatus(byte rawValue)
        {
            LoadProfileStatusFlags status = new LoadProfileStatusFlags();

            status.SetFlag(LoadProfileStatusValues.PowerUp, (rawValue & (1 << 0)) != 0);
            status.SetFlag(LoadProfileStatusValues.PowerDown, (rawValue & (1 << 1)) != 0);
            status.SetFlag(LoadProfileStatusValues.LoadProfileReset, (rawValue & (1 << 2)) != 0);
            status.SetFlag(LoadProfileStatusValues.ParametersChanged, (rawValue & (1 << 3)) != 0);
            status.SetFlag(LoadProfileStatusValues.ClockSynchronization, (rawValue & (1 << 4)) != 0);
            status.SetFlag(LoadProfileStatusValues.Overflow, (rawValue & (1 << 5)) != 0);
            status.SetFlag(LoadProfileStatusValues.ClockAdjusted, (rawValue & (1 << 6)) != 0);
            status.SetFlag(LoadProfileStatusValues.Invalid, (rawValue & (1 << 7)) != 0);

            return status;

        }

    }
}
