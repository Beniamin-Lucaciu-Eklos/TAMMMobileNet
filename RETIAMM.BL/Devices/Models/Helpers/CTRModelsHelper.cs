using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models.Helpers
{
    public class CTRModelsHelper
    {
        public static bool IsMatched(IDeviceModel model, string cca, string cia)
        {
            List<CcaCiaAssociations> ccaCiaAssociations = model.CcaCiaAssociations();

            //Nel dubbio diciamo che matcha
            if (ccaCiaAssociations == null || ccaCiaAssociations.Count == 0)
                return true;

            if (cca.IsNullOrEmpty() && cia.IsNullOrEmpty())
                return true; 

            foreach(CcaCiaAssociations ass in ccaCiaAssociations)
            {
                foreach (string ciaModel in ass.CiaArray)
                {
                    if (!ciaModel.IsNullOrEmpty() && !cia.IsNullOrEmpty() && cia.Contains(ciaModel)) //nel model potrebbe esserci solo una parte del cia completo per essere sicuri di coprire tutti i possibili cia
                    {
                        return true; //Ci basta che matchi il cia
                    }
                    else if (ciaModel.IsNullOrEmpty() && cia.IsNullOrEmpty())
                    {
                        //Valutiamo che il CCA matchi
                        if ((ass.Cca.IsNullOrEmpty() && cca.IsNullOrEmpty()) || (!ass.Cca.IsNullOrEmpty() && !cca.IsNullOrEmpty() && cca.Contains(ass.Cca)))
                            return true;
                    }
                }
            }

            return false;
        }
    }
}
