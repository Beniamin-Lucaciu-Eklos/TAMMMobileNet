using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Helpers
{
    public static class DLMSUnitMeasuresHelper
    {
        private static readonly Lazy<Dictionary<UnitMeasures, ushort>> _unitMeasuresMap = new Lazy<Dictionary<UnitMeasures, ushort>>(BuildUnitMeasuresMap);

        //EX99:  TODO: to be completed with all unit measures from BlueBook 
        private static Dictionary<UnitMeasures, ushort> BuildUnitMeasuresMap()
        {
            Dictionary<UnitMeasures, ushort> map = new Dictionary<UnitMeasures, ushort>();

            map.Add(UnitMeasures.Seconds, 7);
            map.Add(UnitMeasures.W, 27);
            map.Add(UnitMeasures.VA, 28);
            map.Add(UnitMeasures.Var, 29);
            map.Add(UnitMeasures.Wh, 30);
            map.Add(UnitMeasures.Varh, 32);
            map.Add(UnitMeasures.A, 33);
            map.Add(UnitMeasures.V, 35);
            map.Add(UnitMeasures.Hz, 44);
            map.Add(UnitMeasures.Percent, 56);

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