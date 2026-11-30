using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Xml.XPath;
using System.Diagnostics;
using System.Deployment.Application;

namespace RETIAMM.Client
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                string filePathName = Path.Combine(Application.StartupPath, "RETIAMM.exe");
                Process.Start(filePathName, "/INTERNAL_TEST ON");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().FullName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}