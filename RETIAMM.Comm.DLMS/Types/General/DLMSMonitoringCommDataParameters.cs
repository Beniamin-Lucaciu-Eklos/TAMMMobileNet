using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    /// <summary>
    /// Based on UNI/TSMonitoring Communication Data structure.
    /// </summary>
    public class DLMSMonitoringCommDataParameters
    {
        public uint NumberOfActivations { get; set; }
        public uint TotalTimeOfActivity { get; set; }
        public uint NumberOfNetworkRegistrations { get; set; }
        public uint TotalTimeSpentInNetworkRegistration { get; set; }
        public uint NumberOfSentByte { get; set; }
        public uint NumberOfReceivedByte { get; set; }
        public uint TotalTimeSpentInDeepSleep { get; set; }
        public uint TotalTimeSpentInPaging { get; set; }
        public uint NumberOfReceivedFirmwarePacket { get; set; }

        public DLMSMonitoringCommDataParameters()
        {
            NumberOfActivations = 0;
            TotalTimeOfActivity = 0;
            NumberOfNetworkRegistrations = 0;
            TotalTimeSpentInNetworkRegistration = 0;
            NumberOfSentByte = 0;
            NumberOfReceivedByte = 0;
            TotalTimeSpentInDeepSleep = 0;
            TotalTimeSpentInPaging = 0;
            NumberOfReceivedFirmwarePacket = 0;
        }

        public void SetMonitoringCommDataParameters(object val)
        {
            object[] monitoingCommDataStructure = (object[])val;

            NumberOfActivations = Convert.ToUInt32(monitoingCommDataStructure[0]);
            TotalTimeOfActivity = Convert.ToUInt32(monitoingCommDataStructure[1]);
            NumberOfNetworkRegistrations = Convert.ToUInt32(monitoingCommDataStructure[2]);
            TotalTimeSpentInNetworkRegistration = Convert.ToUInt32(monitoingCommDataStructure[3]);
            NumberOfSentByte = Convert.ToUInt32(monitoingCommDataStructure[4]);
            NumberOfReceivedByte = Convert.ToUInt32(monitoingCommDataStructure[5]);
            TotalTimeSpentInDeepSleep = Convert.ToUInt32(monitoingCommDataStructure[6]);
            TotalTimeSpentInPaging = Convert.ToUInt32(monitoingCommDataStructure[7]);
            NumberOfReceivedFirmwarePacket = Convert.ToUInt32(monitoingCommDataStructure[8]);
        }
    }
}
