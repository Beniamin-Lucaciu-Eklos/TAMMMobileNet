using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Readings;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for DataReadingDownloadedInfoBoxReadUserControl.xaml
    /// </summary>
    public partial class DataReadingDownloadedInfoBoxReadUserControl : UserControl
    {
        public DataReadingDownloadedInfoBoxReadUserControl()
        {
            InitializeComponent();
        }

        public DataReadingDownloadedInfoBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            spContent.Children.Add(new NoDataInfoUserControl());

            //Consumi e misure

            if (MonthlyEnergySamplesFromToDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new MonthlyEnergySamplesFromToDownloadedInfoReadUserControl());

            if (DailyEnergySamplesFromToDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new DailyEnergySamplesFromToDownloadedInfoReadUserControl());

            if (DailyLoadProfileDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new DailyLoadProfileDownloadedInfoReadUserControl());

            if (TraceEnergySamplesFromToDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new TraceEnergySamplesFromToDownloadedInfoReadUserControl());            

            if (SlaveLogsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new SlaveLogsDownloadedInfoReadUserControl());

            if (TracePHDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new TracePHDownloadedInfoReadUserControl());

            if (TraceTHDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new TraceTHDownloadedInfoReadUserControl());

            if (TraceQMHDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new TraceQMHDownloadedInfoReadUserControl());

            if (TraceQBHDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new TraceQBHDownloadedInfoReadUserControl());

            //Liste

            if (NotEnrolledDetectedListDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new NotEnrolledDetectedListDownloadedInfoReadUserControl());

            if (EnrolledDetectedListDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new EnrolledDetectedListDownloadedInfoReadUserControl());

            if (WhiteListDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new WhiteListDownloadedInfoReadUserControl());

            if (BlackListEntriesInUseReadUserControl.Supports(model))
                spContent.Children.Add(new BlackListEntriesInUseReadUserControl());

            //Eventi

            if (MetrologicalLogBookDownloadedInfoDLMSUniTSReadUserControl.Supports(model))
                spContent.Children.Add(new MetrologicalLogBookDownloadedInfoDLMSUniTSReadUserControl());

            if (MetrologicalLogBookDownloadedInfoCTRReadUserControl.Supports(model))
                spContent.Children.Add(new MetrologicalLogBookDownloadedInfoCTRReadUserControl());

            if (EventLogBookDownloadedInfoDLMSUniTSReadUserControl.Supports(model))
                spContent.Children.Add(new EventLogBookDownloadedInfoDLMSUniTSReadUserControl());

            if (AlarmsDatabaseDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new AlarmsDatabaseDownloadedInfoReadUserControl());

            if (EventsDatabaseDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new EventsDatabaseDownloadedInfoReadUserControl());

            if (StandardEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new StandardEventsDownloadedInfoReadUserControl());

            if (PowerContractEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new PowerContractEventsDownloadedInfoReadUserControl());

            if (FirmwareEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new FirmwareEventsDownloadedInfoReadUserControl());

            if (SynchronizationEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new SynchronizationEventsDownloadedInfoReadUserControl());

            if (ConfigurationEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new ConfigurationEventsDownloadedInfoReadUserControl());

            if (DisconnectControlEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new DisconnectControlEventsDownloadedInfoReadUserControl());

            if (PowerFailuresEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new PowerFailuresEventsDownloadedInfoReadUserControl());

            if (QualityOfServiceEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new QualityOfServiceEventsDownloadedInfoReadUserControl());

            if (FraudEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new FraudEventsDownloadedInfoReadUserControl());

            if (DemandManagementEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new DemandManagementEventsDownloadedInfoReadUserControl());

            if (CommonEventsDownloadedInfoReadUserControl.Supports(model))
                spContent.Children.Add(new CommonEventsDownloadedInfoReadUserControl());

            
        }

        public static bool Supports(IDeviceModel model)
        {
            return MetrologicalLogBookDownloadedInfoDLMSUniTSReadUserControl.Supports(model)
                    || MetrologicalLogBookDownloadedInfoCTRReadUserControl.Supports(model)
                    || EventLogBookDownloadedInfoDLMSUniTSReadUserControl.Supports(model)
                    || DailyLoadProfileDownloadedInfoReadUserControl.Supports(model)
                    || NotEnrolledDetectedListDownloadedInfoReadUserControl.Supports(model)
                    || EnrolledDetectedListDownloadedInfoReadUserControl.Supports(model)
                    || WhiteListDownloadedInfoReadUserControl.Supports(model)
                    || BlackListEntriesInUseReadUserControl.Supports(model)
                    || SlaveLogsDownloadedInfoReadUserControl.Supports(model)
                    || TracePHDownloadedInfoReadUserControl.Supports(model)
                    || TraceTHDownloadedInfoReadUserControl.Supports(model)
                    || TraceQMHDownloadedInfoReadUserControl.Supports(model)
                    || TraceQBHDownloadedInfoReadUserControl.Supports(model)
                    || AlarmsDatabaseDownloadedInfoReadUserControl.Supports(model)
                    || EventsDatabaseDownloadedInfoReadUserControl.Supports(model)
                    || StandardEventsDownloadedInfoReadUserControl.Supports(model)
                    || PowerContractEventsDownloadedInfoReadUserControl.Supports(model)
                    || FirmwareEventsDownloadedInfoReadUserControl.Supports(model)
                    || SynchronizationEventsDownloadedInfoReadUserControl.Supports(model)
                    || ConfigurationEventsDownloadedInfoReadUserControl.Supports(model)
                    || DisconnectControlEventsDownloadedInfoReadUserControl.Supports(model)
                    || PowerFailuresEventsDownloadedInfoReadUserControl.Supports(model)
                    || QualityOfServiceEventsDownloadedInfoReadUserControl.Supports(model)
                    || FraudEventsDownloadedInfoReadUserControl.Supports(model)
                    || DemandManagementEventsDownloadedInfoReadUserControl.Supports(model)
                    || CommonEventsDownloadedInfoReadUserControl.Supports(model)
                    || DailyEnergySamplesFromToDownloadedInfoReadUserControl.Supports(model)
                    || MonthlyEnergySamplesFromToDownloadedInfoReadUserControl.Supports(model)
                    || TraceEnergySamplesFromToDownloadedInfoReadUserControl.Supports(model);
        }
    }
}
