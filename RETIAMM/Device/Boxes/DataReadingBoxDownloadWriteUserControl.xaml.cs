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
    /// Interaction logic for DataReadingBoxDownloadWriteUserControl.xaml
    /// </summary>
    public partial class DataReadingBoxDownloadWriteUserControl : UserControl
    {
        public DataReadingBoxDownloadWriteUserControl()
        {
            InitializeComponent();
        }

        public DataReadingBoxDownloadWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            //Consumi e misure

            if (MonthlyEnergySamplesFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new MonthlyEnergySamplesFromToDownloadWriteUserControl());

            if (DailyEnergySamplesFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new DailyEnergySamplesFromToDownloadWriteUserControl());

            if (DailyLoadProfileDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new DailyLoadProfileDownloadWriteUserControl());

            if (TraceEnergySamplesFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new TraceEnergySamplesFromToDownloadWriteUserControl());            

            if (SlaveLogsDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new SlaveLogsDownloadWriteUserControl());

            if (TracePHDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new TracePHDownloadWriteUserControl());

            if (TraceTHDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new TraceTHDownloadWriteUserControl());

            if (TraceQMHDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new TraceQMHDownloadWriteUserControl());

            if (TraceQBHDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new TraceQBHDownloadWriteUserControl());

            //Liste

            if (NotEnrolledDetectedListDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new NotEnrolledDetectedListDownloadWriteUserControl());

            if (EnrolledDetectedListDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new EnrolledDetectedListDownloadWriteUserControl());

            if (WhiteListDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new WhiteListDownloadWriteUserControl());

            if (BlackListDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new BlackListDownloadWriteUserControl());

            //Eventi

            if (MetrologicalLogBookDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new MetrologicalLogBookDownloadWriteUserControl());

            if (EventLogBookDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new EventLogBookDownloadWriteUserControl());            

            if (AlarmsDatabaseDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new AlarmsDatabaseDownloadWriteUserControl());

            if (EventsDatabaseDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new EventsDatabaseDownloadWriteUserControl());

            if (StandardEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new StandardEventsFromToDownloadWriteUserControl());

            if (PowerContractEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new PowerContractEventsFromToDownloadWriteUserControl());

            if (FirmwareEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new FirmwareEventsFromToDownloadWriteUserControl());

            if (SynchronizationEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new SynchronizationEventsFromToDownloadWriteUserControl());

            if (ConfigurationEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new ConfigurationEventsFromToDownloadWriteUserControl());

            if (DisconnectControlEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new DisconnectControlEventsFromToDownloadWriteUserControl());

            if (PowerFailuresEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new PowerFailuresEventsFromToDownloadWriteUserControl());

            if (QualityOfServiceEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new QualityOfServiceEventsFromToDownloadWriteUserControl());

            if (FraudEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new FraudEventsFromToDownloadWriteUserControl());

            if (DemandManagementEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new DemandManagementEventsFromToDownloadWriteUserControl());

            if (CommonEventsFromToDownloadWriteUserControl.Supports(model))
                spContent.Children.Add(new CommonEventsFromToDownloadWriteUserControl());

                
        }

        public static bool Supports(IDeviceModel model)
        {
            return MetrologicalLogBookDownloadWriteUserControl.Supports(model)
                    || EventLogBookDownloadWriteUserControl.Supports(model)
                    || DailyLoadProfileDownloadWriteUserControl.Supports(model)
                    || NotEnrolledDetectedListDownloadWriteUserControl.Supports(model)
                    || EnrolledDetectedListDownloadWriteUserControl.Supports(model)
                    || WhiteListDownloadWriteUserControl.Supports(model)
                    || BlackListDownloadWriteUserControl.Supports(model)
                    || SlaveLogsDownloadWriteUserControl.Supports(model)
                    || TracePHDownloadWriteUserControl.Supports(model)
                    || TraceTHDownloadWriteUserControl.Supports(model)
                    || TraceQMHDownloadWriteUserControl.Supports(model)
                    || TraceQBHDownloadWriteUserControl.Supports(model)
                    || AlarmsDatabaseDownloadWriteUserControl.Supports(model)
                    || EventsDatabaseDownloadWriteUserControl.Supports(model)
                    || StandardEventsFromToDownloadWriteUserControl.Supports(model)
                    || PowerContractEventsFromToDownloadWriteUserControl.Supports(model)
                    || FirmwareEventsFromToDownloadWriteUserControl.Supports(model)
                    || SynchronizationEventsFromToDownloadWriteUserControl.Supports(model)
                    || ConfigurationEventsFromToDownloadWriteUserControl.Supports(model)
                    || DisconnectControlEventsFromToDownloadWriteUserControl.Supports(model)
                    || PowerFailuresEventsFromToDownloadWriteUserControl.Supports(model)
                    || QualityOfServiceEventsFromToDownloadWriteUserControl.Supports(model)
                    || FraudEventsFromToDownloadWriteUserControl.Supports(model)
                    || DemandManagementEventsFromToDownloadWriteUserControl.Supports(model)
                    || CommonEventsFromToDownloadWriteUserControl.Supports(model)
                    || DailyEnergySamplesFromToDownloadWriteUserControl.Supports(model)
                    || MonthlyEnergySamplesFromToDownloadWriteUserControl.Supports(model)
                    || TraceEnergySamplesFromToDownloadWriteUserControl.Supports(model);
        }
    }
}