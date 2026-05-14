using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace SimpleFileManager
{
    public class FileManagerService
    {
        public List<FileItem> GetItems(string path)
        {
            List<FileItem> items = new List<FileItem>();

            if (!Directory.Exists(path))
            {
                throw new DirectoryNotFoundException("Папка не знайдена");
            }

            string[] directories = Directory.GetDirectories(path);
            string[] files = Directory.GetFiles(path);

            foreach (string directory in directories)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(directory);

                items.Add(new FileItem(
                    directoryInfo.Name,
                    directoryInfo.FullName,
                    "Папка",
                    true
                ));
            }

            foreach (string file in files)
            {
                FileInfo fileInfo = new FileInfo(file);

                items.Add(new FileItem(
                    fileInfo.Name,
                    fileInfo.FullName,
                    fileInfo.Extension,
                    false
                ));
            }

            return items;
        }

        public string GetParentDirectory(string path)
        {
            DirectoryInfo parent = Directory.GetParent(path);

            if (parent == null)
            {
                return path;
            }

            return parent.FullName;
        }

        public void OpenFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Файл не знайдено");
            }

            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = path;
            startInfo.UseShellExecute = true;

            Process.Start(startInfo);
        }
    }
}