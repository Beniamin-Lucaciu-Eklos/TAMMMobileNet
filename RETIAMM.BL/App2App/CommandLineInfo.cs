using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using DBEnum;
using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;

namespace RETIAMM.BL.App2App
{
    public enum CommandLineArg
    {
        [DBValue("/WFA_CODE")]
        WFACode,
        [DBValue("/USERNAME")]
        Username,
        [DBValue("/PASSWORD")]
        Password,
        [DBValue("/OPERATION_CODE")]
        ActivityCause,
        [DBValue("/SERIAL_NUMBER")]
        SerialNumber,
        [DBValue("/PDR")]
        Pdr,
        [DBValue("/SIM_PIN")]
        SimPin,
        [DBValue("/SIM_TEL")]
        SimTel,
        [DBValue("/APN")]
        Apn,
        [DBValue("/APN_USN")]
        ApnUser,
        [DBValue("/APN_PWD")]
        ApnPassword,
        [DBValue("/URI_XML")]
        OdlPathFileName,
        [DBValue("/XML_OUTPUT")]
        OutputPathFileName,
        [DBValue("/INTERNAL_TEST")]
        InternalTest,
    }

    public class CommandLineInfo
    {
        public CommandLineInfo()
        {
            Arguments = new Dictionary<CommandLineArg, string>();
            DBEnum<CommandLineArg>.GetConstants().Each(x => Arguments.Add(x, null));
        }

        public void Load()
        {
            Load(Environment.GetCommandLineArgs());
        }

        public void Load(string[] args)
        {
            LoadCommandLineArguments(args);
        }

        private void LoadCommandLineArguments(string[] args)
        {
            Arguments.ToArray().Each(x => Arguments[x.Key] = null);
            HasArgs = args != null && args.Length > 1;

            Func<string, CommandLineArg?> getKnownArgument = argument =>
            {
                CommandLineArg cla;
                return DBEnum<CommandLineArg>.TryParseDBValue(argument, out cla) ? cla : (CommandLineArg?)null;
            };

            for (int i = 0; i < args.Length; i++)
            {
                string argument = !args[i].IsNullOrWhiteSpace() ? args[i].Trim() : null;

                CommandLineArg? cla = getKnownArgument(argument);
                if (cla != null)
                {
                    if (i + 1 < args.Length && getKnownArgument(args[i + 1]) == null)
                        Arguments[cla.Value] = args[i + 1].With(x => x.Trim());
                }
            }
        }

        public Dictionary<CommandLineArg, string> Arguments { get; private set; }

        public bool HasArgs { get; private set; }
    }
}
