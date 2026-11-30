using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;

namespace RETIAMM.BL.LocalStore
{
    public abstract class LocalStoreManager
    {
        protected static readonly string InfoFileName = "RETIAMMInfo.txt";
        protected string _storeRootPath;

        public LocalStoreManager(string storeRootPath)
        {
            _storeRootPath = storeRootPath;
        }

        public virtual bool ExistsFile(string idn, DeviceModelNames modelName, string fileName)
        {
            string pathFileName = BuildStorePathFileName(idn, modelName, fileName);
            return File.Exists(pathFileName);
        }

        public virtual string AcquireFile(string idn, DeviceModelNames modelName, string fileName, byte[] fileContent)
        {
            try
            {
                string destinationPath = EnsureStorePath(idn, modelName);
                string pathFileName = Path.Combine(destinationPath, fileName);
                File.WriteAllBytes(pathFileName, fileContent);

                UpdateInfoFile(destinationPath, pathFileName);
                return pathFileName;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public virtual string AcquireFile(string idn, DeviceModelNames modelName, string sourcePathFileName)
        {
            try
            {
                string destinationPath = EnsureStorePath(idn, modelName);
                string pathFileName = CopyFile(sourcePathFileName, destinationPath);
                UpdateInfoFile(destinationPath, pathFileName);
                return pathFileName;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        protected virtual string EnsureStorePath(string idn, DeviceModelNames modelName)
        {
            string path = BuildStorePath(idn, modelName);
            Directory.CreateDirectory(path);
            return path;
        }

        public virtual string BuildStorePathFileName(string idn, DeviceModelNames modelName, string fileName)
        {
            string path = BuildStorePath(idn, modelName);
            string pathFileName = Path.Combine(path, fileName);
            return pathFileName;
        }

        public virtual string BuildStorePath(string idn, DeviceModelNames modelName)
        {
            string cleanIdn = !idn.IsNullOrWhiteSpace() ? idn.Trim() : null;
            string path = Path.Combine(_storeRootPath, string.Format(@"{0}\{1}", cleanIdn, modelName));
            return path;
        }

        protected virtual string CopyFile(string sourcePathFileName, string destinationFolder)
        {
            string destinationPathFileName = Path.Combine(destinationFolder, Path.GetFileName(sourcePathFileName));
            File.Copy(sourcePathFileName, destinationPathFileName, true);
            return destinationPathFileName;
        }

        public virtual string GetPredefinedFileName(string idn, DeviceModelNames modelName)
        {
            try
            {
                string folder = BuildStorePath(idn, modelName);
                string infoFilePath = Path.Combine(folder, InfoFileName);
                string content = null;

                if (File.Exists(infoFilePath))
                    content = File.ReadAllText(infoFilePath);

                return content;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        protected virtual void UpdateInfoFile(string path, string content)
        {
            string infoPathFileName = Path.Combine(path, InfoFileName);
            string folder = Path.GetDirectoryName(infoPathFileName);

            Directory.CreateDirectory(folder);
            if (File.Exists(infoPathFileName))
                File.SetAttributes(infoPathFileName, File.GetAttributes(infoPathFileName) & ~FileAttributes.Hidden);

            File.WriteAllText(infoPathFileName, content);
            File.SetAttributes(infoPathFileName, File.GetAttributes(infoPathFileName) | FileAttributes.Hidden);
        }
    }
}
