using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM
{
    public partial class App
    {
        private void DebugPreLoadCommandLine()
        {
            if (RETIAMMDebug.DEBUG_APP2APP)
            {
                string dataTemplatesPath = AppDomain.CurrentDomain.BaseDirectory + "..\\Data Templates";
                string outputPath = App.Settings.OutputPath;
                string[] args;

                args = new string[] { "/WFA_CODE","fewew34rf34f3434c4crt3cf34cfc34cf34!2132133z21?==818w2110",
                                            "/USERNAME", "tamm",
                                            "/PASSWORD", "1a2s3d4F?",
                                            "/OPERATION_CODE", "DD, NI, GC",
                                            "/SERIAL_NUMBER999","SMGR034015003270", //Samgas 169
                                            "/SERIAL_NUMBER999","SMGR034115006648", //GSM"
                                            "/SERIAL_NUMBER999","327452934", //FIO"
                                            "/PDR999","12345678901235",
                                            "/URI_XML2", dataTemplatesPath +"\\WorkOrderForImport1.0.xml",
                                            "/XML_OUTPUT", outputPath + "\\!IntegrationOutput.xml",
                                            "/SIM_PIN", "1378",
                                            "/SIM_TEL", "0578345345",
                                            "/APN", "sample apn App2APP",
                                            "/APN_USN", "sample apn user App2APP",
                                            "/APN_PWD", "sample apn password App2APP"};
                CommandLine.Load(args);
            }
        }
    }
}
