using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;
using System.Collections.ObjectModel;
using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.Devices;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.BL
{
    public static class DBEnums
    {
        /// <summary>
        /// Enumerato per la gestione delle Trace
        /// G = Gas    
        /// E = Energia Elettrica
        /// H = Acqua
        /// S= Smart Grid
        /// P = Protezione catodica
        /// L = GPL
        /// </summary>
        public enum GrandezzaTrace
        {
            [DBValue("PMM")]
            [DBDescription("Pressione")]
            [DBTags("G")]
            [DBToolTip("Pressione media oraria (barA)")]
            [DBUom("barA")]
            Pressione,
            [DBValue("QBH")]
            [DBDescription("Portata convertita")]
            [DBTags("G")]
            [DBToolTip("Portata oraria convertita (SMc/h)")]
            [DBUom("SMc/h")]
            Portata_Corretta,
            [DBValue("TOM")]
            [DBDescription("Temperatura")]
            [DBTags("G")]
            [DBToolTip("Temperatura media oraria (°K)")]
            [DBUom("°K")]
            Temperatura,
            [DBValue("QMH")]
            [DBDescription("Portata misurata")]
            [DBTags("G,H,L")]
            [DBToolTip("Portata oraria misurata (Mc/h)")]
            [DBUom("Mc/h")]
            Portata_Misurata,
            [DBValue("DPS")]
            [DBDescription("Differenza di Potenziale")]
            [DBTags("P")]
            [DBToolTip("Differenza Potenziale (V)")]
            [DBUom("V")]
            Differenza_di_Potenziale,
            [DBValue("CRS")]
            [DBDescription("Corrente")]
            [DBTags("P")]
            [DBToolTip("Corrente (A)")]
            [DBUom("A")]
            Corrente,
            [DBValue("TES")]
            [DBDescription("Tensione")]
            [DBTags("P")]
            [DBToolTip("Tensione (V)")]
            [DBUom("V")]
            Tensione
        }

        public enum ValiditaDato
        {
            [DBValue("2")]
            [DBDescription("Null")]
            Null,
            [DBValue("0")]
            [DBDescription("OK")]
            Ok,
            [DBValue("1")]
            [DBDescription("OutOfRange")]
            OutOfRange,
            [DBValue("3")]
            [DBDescription("Invalid")]
            Invalid,
            [DBValue("4")]
            [DBDescription("Maintenance")]
            Maintenance
        }

        public enum StatoOraLegale
        {
            [DBValue("S")]
            [DBDescription("Si")]
            OraLegale,
            [DBValue("N")]
            [DBDescription("No")]
            NonOraLegale
        }


        public enum TipoLettura
        {
            [DBValue("C")]
            [DBDescription("Chiusura mese")]
            ChiusuraMese,
            [DBValue("A")]
            [DBDescription("Iniziale")]
            Iniziale,
            [DBValue("Z")]
            [DBDescription("Finale")]
            Finale,
            [DBValue("I")]
            [DBDescription("Istantanea")]
            Istantanea,
            [DBValue("G")]
            [DBDescription("Giornaliera")]
            Giornaliera
        }

        public enum GrandezzaLettura
        {
            [DBValue("PCM")]
            [DBDescription("Portata massima convertita")]
            [DBUom("SMc/h")]
            [DBToolTip("Portata massima convertita (SMc/h)")]
            [DBTags("G")]
            Portata_Massima_Corretta,
            [DBValue("PMR")]
            [DBDescription("Portata massima Misurata")] // anche per H2O
            [DBUom("Mc/h")]
            [DBToolTip("Portata massima misurata (Mc/h)")]
            [DBTags("G,H")]
            Portata_Massima_Misurata,
            [DBValue("VGR")]
            [DBDescription("Volume giorn. convertito")]
            [DBUom("SMc")]
            [DBToolTip("Volume giornaliero convertito (Smc)")]
            [DBTags("G")]
            Volume_Giorno_Corretto,
            [DBValue("VGM")]
            [DBDescription("Volume giorn. misurato")]
            [DBUom("Mc")]
            [DBToolTip("Volume giornaliero misurato (Mc)")]
            [DBTags("G")]
            Volume_Giorno_Misurato,
            [DBValue("VTR")]
            [DBDescription("Totalizzatore giorn. convertito")]
            [DBUom("SMc")]
            [DBToolTip("Totalizzatore volumi giornalieri convertiti (SMc)")]
            [DBTags("G")]
            Totalizzatore_Giorno_Corretto,
            [DBValue("VTE")]
            [DBDescription("Totalizzatore giorn. misurato in errore")]
            [DBUom("Mc")]
            [DBToolTip("Totalizzatore volumi giornalieri misurati in errore (Mc)")]
            [DBTags("G")]
            Totalizzatore_Giorno_Errore,
            [DBValue("VTM")]
            [DBDescription("Totalizzatore giorn. misurato")]
            [DBUom("Mc")]
            [DBToolTip("Totalizzatore volumi giornalieri misurati (Mc)")]   // anche per H2O
            [DBTags("G,H")]
            Totalizzatore_Giorno_Misurato,
            [DBValue("VAC")]
            [DBDescription("Totalizzatore assoluto convertito")]
            [DBUom("SMc")]
            [DBToolTip("Totalizzatore volumi assoluti convertiti (SMc)")]
            [DBTags("G")]
            Volume_Assoluto_Convertito,
            [DBValue("VAM")]
            [DBDescription("Totalizzatore assoluto misurato")]          //anche per H2O
            [DBUom("Mc")]
            [DBToolTip("Totalizzatore volumi assoluti misurati (Mc)")]
            [DBTags("G,H")]
            Volume_Assoluto_Misurato,

            // protezione catodica

            [DBValue("VMP")]
            [DBDescription("Misurazione Differenza di Potenziale")]
            [DBUom("V")]
            [DBToolTip("Misurazione Differenza di Potenziale")]
            [DBTags("P")]
            Differenza_Di_Potenziale,
            [DBValue("VMI")]
            [DBDescription("Misurazione Corrente")]
            [DBUom("A")]
            [DBToolTip("Misurazione Corrente")]
            [DBTags("P")]
            Corrente,
            [DBValue("VMV")]
            [DBDescription("Misurazione Tensione")]
            [DBUom("V")]
            [DBToolTip("Misurazione Tensione")]
            [DBTags("P")]
            Tensione,

            // elettricità

            [DBValue("APT")]
            [DBDescription("EnAttiva_Prelievo_Totalizzatore")]
            [DBUom("Wh")]
            [DBToolTip("Totalizzatore Energia Attiva Prelievo")]
            [DBTags("E")]
            Tot_EnAttiva_Pre,
            [DBValue("AST")]
            [DBDescription("EnAttiva_Scambio_Totalizzatore")]
            [DBUom("Wh")]
            [DBToolTip("Totalizzatore Energia Attiva Scambio")]
            [DBTags("E")]
            Tot_EnAttiva_Sc,
            [DBValue("IPT")]
            [DBDescription("EnReattivaInd_Prelievo_Totalizzatore")]
            [DBUom("varh")]
            [DBToolTip("Totalizzatore Energia Reattiva Induttiva Prelievo")]
            [DBTags("E")]
            Tot_EReattivaInd_Pre,
            [DBValue("CPT")]
            [DBDescription("EnReattivaCap_Prelievo_Totalizzatore")]
            [DBUom("varh")]
            [DBToolTip("Totalizzatore Energia Reattiva Capacitiva Prelievo")]
            [DBTags("E")]
            Tot_EReattivaCap_Pre,
            [DBValue("IST")]
            [DBDescription("EnReattivaInd_Scambio_Totalizzatore")]
            [DBUom("varh")]
            [DBToolTip("Totalizzatore Energia Reattiva Induttiva Scambio")]
            [DBTags("E")]
            Tot_EReattivaInd_Sc,
            [DBValue("CST")]
            [DBDescription("EnReattivaCap_Scambio_Totalizzatore")]
            [DBUom("varh")]
            [DBToolTip("Totalizzatore Energia Reattiva Capacitiva Scambio")]
            [DBTags("E")]
            Tot_EReattivaCap_Sc,
            [DBValue("PPA")]
            [DBDescription("PiccoPotenza_Attiva")]
            [DBUom("W")]
            [DBToolTip("Picco Potenza Attiva")]
            [DBTags("E")]
            PiccoPotenza,
        }
    }
}
