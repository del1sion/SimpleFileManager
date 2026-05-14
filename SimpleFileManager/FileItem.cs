namespace SimpleFileManager
{
    public class FileItem
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public string Type { get; set; }
        public bool IsDirectory { get; set; }

        public FileItem(string name, string fullPath, string type, bool isDirectory)
        {
            Name = name;
            FullPath = fullPath;
            Type = type;
            IsDirectory = isDirectory;
        }
    }
}