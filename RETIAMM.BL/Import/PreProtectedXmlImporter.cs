using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;

namespace RETIAMM.BL.Import
{
    public class PreProtectedXmlImporter : XmlImporter
    {
        private const string DefaultNamespaceUri = null;

        public PreProtectedOutcome PreProtectedOutcome { get; protected set; }

        public PreProtectedXmlImporter(string xmlPathFileName)
            : base(xmlPathFileName, null, false)
        {
            PreProtectedOutcome = new PreProtectedOutcome();
        }

        protected override string NamespaceUri { get { return DefaultNamespaceUri; } }

        public override void DoIt()
        {
            try
            {
                XmlNode rootElement = Document.DocumentElement;

                PreProtectedOutcome.SerialNumber = rootElement.GetNodeAttributeTextOrNull("ldn");

                XmlNode nodeComando = rootElement.ChildNodes.Cast<XmlNode>().FirstOrDefault(x => x.Name == "comando");
                ParseComando(nodeComando);

                XmlNode nodeFinestra = rootElement.ChildNodes.Cast<XmlNode>().FirstOrDefault(x => x.Name == "finestra-manutenzione");
                ParseFinestraNode(nodeFinestra);

            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        private void ParseComando(XmlNode nodeComando)
        {
            if (nodeComando != null)
            {
                PreProtectedOutcome.Comando = new Comando();
                PreProtectedOutcome.Comando.ID = nodeComando.GetNodeAttributeTextOrNull("id");
                PreProtectedOutcome.Comando.Value = nodeComando.InnerText;
            }
        }

        private void ParseFinestraNode(XmlNode nodeFinestra)
        {
            if (nodeFinestra != null)
            {
                PreProtectedOutcome.Finestra = new FinestraManutenzione();
                PreProtectedOutcome.Finestra.KeyMT = nodeFinestra.GetNodeAttributeTextOrNull("keymt");
                PreProtectedOutcome.Finestra.UIPassword = nodeFinestra.GetNodeAttributeTextOrNull("ui-password");

                DateTime? startdateValue = null;
                try
                {
                    DateTime dt = XmlConvert.ToDateTime(nodeFinestra.GetNodeAttributeTextOrNull("inizio-validita"), XmlDateTimeSerializationMode.Local);
                    startdateValue = dt;
                }
                catch
                {
                    //intentionally empty
                }

                PreProtectedOutcome.Finestra.StartDate = startdateValue;
                PreProtectedOutcome.Finestra.DurationValidated = nodeFinestra.GetNodeAttributeTextOrNull("durata-validita");
                PreProtectedOutcome.Finestra.Diritti = nodeFinestra.GetNodeAttributeTextOrNull("diritti");
            }
        }
    }
}
