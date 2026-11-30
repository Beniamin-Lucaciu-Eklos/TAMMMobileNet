using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;

namespace RETIAMM.Comm.Ctr.HAL.Common
{
    public class SLACache
    {
        private static Dictionary<string, SlaEntry> slaCacheDictionary;

        // Costruttore statico eseguito alla prima invocazione di un metodo
        // statico della classe
        static SLACache()
        {
            Rinnova();
        }

        public static void Rinnova()
        {
            LoggerManager.GetInstance().Write("Inizio!", LoggerLevel.Information, LoggerType.TextFile);
            string[] keyParts;

            //Qui devo leggere da file e metterli nel dizionario
            slaCacheDictionary = null; // TODO Store.RegistryReader.GetSLAStore();
            SlaEntry currSlaEntry;

            foreach (string key in slaCacheDictionary.Keys)
            {
                currSlaEntry = slaCacheDictionary[key];
                keyParts = key.Split(';');

                LoggerManager.GetInstance().Write("key = " + key, LoggerLevel.Information, LoggerType.TextFile);

                for (int i = 0; i < slaCacheDictionary[key].dati.Length; i++)
                {
                    LoggerManager.GetInstance().Write("currSlaEntry.dati[" + i + "] = " + slaCacheDictionary[key].dati[i], LoggerLevel.Information, LoggerType.TextFile);
                }
            }
        }

        public static SlaEntry getSlaCacheArray(string key)
        {
            SlaEntry slaEntry = new SlaEntry();
            bool getResult = false;
            getResult = slaCacheDictionary.TryGetValue(key, out slaEntry);
            return getResult ? slaEntry : null;
        }
    }
}
