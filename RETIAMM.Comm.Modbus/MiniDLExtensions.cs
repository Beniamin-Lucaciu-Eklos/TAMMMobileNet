using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.Apm;

namespace RETIAMM.Comm.Modbus
{
    public static class MiniDLExtensions
    {
        private static readonly Lazy<Dictionary<UnitMeasures, ushort>> _unitMeasuresMap = new Lazy<Dictionary<UnitMeasures, ushort>>(BuildUnitMeasuresMap);

        private static Dictionary<UnitMeasures, ushort> BuildUnitMeasuresMap()
        {
            Dictionary<UnitMeasures, ushort> map = new Dictionary<UnitMeasures, ushort>();

            map.Add(UnitMeasures.Temperature_C, 0);
            map.Add(UnitMeasures.Temperature_K, 1);
            map.Add(UnitMeasures.Temperature_F, 2);
            map.Add(UnitMeasures.Temperature_R, 3);
            map.Add(UnitMeasures.Pressure_Bar, 16);
            map.Add(UnitMeasures.Pressure_Mbar, 17);
            map.Add(UnitMeasures.Pressure_MPa, 18);
            map.Add(UnitMeasures.Pressure_KPa, 19);
            map.Add(UnitMeasures.Pressure_Kg_cm2, 20);
            map.Add(UnitMeasures.Pressure_Psi, 21);
            map.Add(UnitMeasures.Pressure_mmH2O, 22);
            map.Add(UnitMeasures.Pressure_inH2O, 23);
            map.Add(UnitMeasures.Pressure_Pa, 24);
            map.Add(UnitMeasures.Pressure_HPa, 25);
            map.Add(UnitMeasures.Lenght_M, 32);
            map.Add(UnitMeasures.Lenght_Mm, 33);
            map.Add(UnitMeasures.Lenght_Ft, 34);
            map.Add(UnitMeasures.Lenght_In, 35);
            map.Add(UnitMeasures.Density_Kg_m3, 48);
            map.Add(UnitMeasures.Density_lbm_ft3, 49);
            map.Add(UnitMeasures.Heating_Value_KJ_dm3, 64);
            map.Add(UnitMeasures.Heating_Value_MJ_m3, 65);
            map.Add(UnitMeasures.Heating_Value_Btu_ft3, 66);
            map.Add(UnitMeasures.Heating_Value_Kcal_m3, 67);
            map.Add(UnitMeasures.Viscosity_cP, 80);
            map.Add(UnitMeasures.Viscosity_uP, 81);
            map.Add(UnitMeasures.Flowrate_m3_hr, 96);
            map.Add(UnitMeasures.Flowrate_ft3_hr, 97);
            map.Add(UnitMeasures.Flowrate_m3_s, 98);
            map.Add(UnitMeasures.Flowrate_ft3_s, 99);
            map.Add(UnitMeasures.Flow_m3, 112);
            map.Add(UnitMeasures.Flow_dm3, 113);
            map.Add(UnitMeasures.Flow_in3, 114);
            map.Add(UnitMeasures.Flow_ft3, 115);
            map.Add(UnitMeasures.Constants_Null, 128);
            map.Add(UnitMeasures.Constants_Percent, 129);
            map.Add(UnitMeasures.MassFlowRate_Kg_hr, 144);
            map.Add(UnitMeasures.MassFlowRate_lbm_hr, 145);
            map.Add(UnitMeasures.MassFlowRate_Kg_s, 146);
            map.Add(UnitMeasures.MassFlowRate_lbm_s, 147);
            map.Add(UnitMeasures.EnergyFlowRate_KJ_hr, 160);
            map.Add(UnitMeasures.EnergyFlowRate_Btu_hr, 161);
            map.Add(UnitMeasures.EnergyFlowRate_KCal_hr, 162);
            map.Add(UnitMeasures.EnergyFlowRate_KJ_s, 163);
            map.Add(UnitMeasures.EnergyFlowRate_Btu_s, 164);
            map.Add(UnitMeasures.EnergyFlowRate_KCal_s, 165);
            map.Add(UnitMeasures.PulseWeight_Pulse_Flow, 176);
            map.Add(UnitMeasures.PulseWeight_Flow_Pulse, 177);

            return map;
        }

        public static UnitMeasures GetUnitMeasureFrom(this ushort value)
        {
            if (_unitMeasuresMap.Value.Values.Contains(value))
            {
                var umKvp = _unitMeasuresMap.Value.First(x => x.Value == value);
                return umKvp.Key;
            }
            else
                return UnitMeasures.Undefined;
        }

        public static ushort GetUnitMeasureNumberFrom(this UnitMeasures key)
        {
            if (_unitMeasuresMap.Value.ContainsKey(key))
                return _unitMeasuresMap.Value[key];
            else
                return 0xFFFF;
        }
    }
}
