using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;

namespace RETIAMM.Common
{
    public static class TULogger
    {
        public static void WriteInfo(string message, params object[] args)
        {
            RETIAMMDebug.Log(DebugLogSources.General, message, args);
            TUFramework.Logging.LoggerManager.Info(message, args);
        }

        public static void WriteWarning(string message, params object[] args)
        {
            RETIAMMDebug.Log(DebugLogSources.General, message, args);
            TUFramework.Logging.LoggerManager.Warn(message, args);
        }

        public static void WriteError(string message, params object[] args)
        {
            RETIAMMDebug.Log(DebugLogSources.General, message, args);
            TUFramework.Logging.LoggerManager.Error(message, args);
        }

        public static void WriteError(Exception ex, string additionalMessage, params object[] additionalParams)
        {
            string finalMessage = string.Format(additionalMessage, additionalParams) + " " + GetExceptionDetailedMessage(ex);
            RETIAMMDebug.Log(DebugLogSources.General, finalMessage);

            TUFramework.Logging.LoggerManager.Error(finalMessage);
        }

        public static void WriteError(Exception ex)
        {
            string message = GetExceptionDetailedMessage(ex);
            RETIAMMDebug.Log(DebugLogSources.General, message);
            TUFramework.Logging.LoggerManager.Error(message);
        }

        public static void WriteDBError(Exception ex, DataProvider dp)
        {
            StringBuilder sbMessage = new StringBuilder();
            if (ex != null)
            {
                sbMessage.AppendFormat("DB access error executing: {0}{1}", dp.With(x => x.LastQuery), Environment.NewLine);
                sbMessage.AppendLine(GetExceptionDetailedMessage(ex));
            }
            else
                sbMessage.AppendLine("No exception to log");

            RETIAMMDebug.Log(DebugLogSources.General, sbMessage.ToString());
            TUFramework.Logging.LoggerManager.Error(sbMessage.ToString());
        }

        private static string GetExceptionDetailedMessage(Exception ex)
        {
            StringBuilder sbMessage = new StringBuilder();

            if (ex != null)
            {
                string newLineMask = "{0}: {1}" + Environment.NewLine;
                Action<Exception> appendException = new Action<Exception>(exception =>
                {
                    sbMessage.AppendFormat(newLineMask, "Type", exception.GetType().FullName);
                    sbMessage.AppendFormat(newLineMask, "Message", exception.Message ?? string.Empty);
                    sbMessage.AppendFormat(newLineMask, "Stack trace", Environment.NewLine + exception.StackTrace ?? string.Empty);

                });

                appendException(ex);
                if (ex.InnerException != null)
                {
                    sbMessage.AppendFormat(newLineMask, "Base Exception", string.Empty);
                    appendException(ex.GetBaseException());
                }
            }
            else
                sbMessage.AppendLine("No exception to log");

            return sbMessage.ToString();
        }
    }
}
