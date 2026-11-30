using RETIAMM.Comm.Dlms;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Tasks.Dlms.Readings
{
    public abstract class DLMSHistoricalDataDownloader
    {
        protected int DownloadedItemsCount;

        public DLMSHistoricalDataDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
        {
            this.Task = task;
            this.ReadOperation = ope;
        }

        public void DoIt()
        {
            Task.IsProgressIndeterminate = true;

            PerformPreLoadSequence();

            SetupSearchCriteria();

            Task.IsProgressIndeterminate = false;

            DownloadedItemsCount = 0;
            bool firstSearch = true;
            while (DownloadedItemsCount < ToDownloadItemsCount && (IsSearchApplicable() || firstSearch))
            {
                firstSearch = false;
                int progressPercentage = (int)(DownloadedItemsCount * 100 / ToDownloadItemsCount);
                string progressDescription = string.Format(ReadOperationDescriptionMask, DownloadedItemsCount, ToDownloadItemsCount);

                if (!Task.CanPerform(progressDescription, progressPercentage))
                {
                    throw new TaskCanceledException();
                }

                Task.PerformOperation(ReadOperation, CaptureObjects);
                if (ReadOperation.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(ReadOperation.ResultDescription);

                DownloadedItemsCount += CollectItems();
                SetupNextSearchCriteria();
            }
        }

        protected DeviceActivityTaskBaseForDlms<Exception> Task { get; private set; }

        protected IDeviceOperation ReadOperation { get; private set; }

        protected abstract DLMSFieldBase CaptureObjects { get; }
        protected abstract string ReadOperationDescriptionMask { get; set; }
        protected abstract void PerformPreLoadSequence();
        protected abstract int MaxBufferSize { get; }
        protected abstract uint ToDownloadItemsCount { get; }
        protected abstract void SetupSearchCriteria();
        protected abstract void SetupNextSearchCriteria();
        protected abstract int CollectItems();

        public int ResultNumber { get { return DownloadedItemsCount; } }

        protected abstract bool IsSearchApplicable();
    }
}