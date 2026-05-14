using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace SimpleFileManager
{
    public partial class Form1 : Form
    {
        private string currentPath;
        private FileItem selectedItem;
        private FileManagerService fileManagerService;

        public Form1()
        {
            InitializeComponent();

            fileManagerService = new FileManagerService();
            currentPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            filePathTextBox.Text = currentPath;
            LoadDirectory(currentPath);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            filePathTextBox.Text = currentPath;
            LoadDirectory(currentPath);
        }

        private void LoadDirectory(string path)
        {
            try
            {
                listView1.Items.Clear();

                List<FileItem> items = fileManagerService.GetItems(path);

                foreach (FileItem item in items)
                {
                    ListViewItem listViewItem = new ListViewItem(item.Name);

                    if (item.IsDirectory)
                    {
                        listViewItem.ImageIndex = 0;
                    }
                    else
                    {
                        listViewItem.ImageIndex = 1;
                    }

                    listViewItem.Tag = item;
                    listView1.Items.Add(listViewItem);
                }

                currentPath = path;
                filePathTextBox.Text = currentPath;

                fileNameLabel.Text = "FileName: -";
                fileTypeLabel.Text = "File Type: -";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка відкриття папки: " + ex.Message);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            string parentPath = fileManagerService.GetParentDirectory(currentPath);
            LoadDirectory(parentPath);
        }

        private void goButton_Click(object sender, EventArgs e)
        {
            string path = filePathTextBox.Text;

            if (Directory.Exists(path))
            {
                LoadDirectory(path);
            }
            else
            {
                MessageBox.Show("Такої папки не існує");
            }
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (selectedItem == null)
            {
                return;
            }

            try
            {
                if (selectedItem.IsDirectory)
                {
                    LoadDirectory(selectedItem.FullPath);
                }
                else
                {
                    fileManagerService.OpenFile(selectedItem.FullPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка відкриття: " + ex.Message);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                return;
            }

            selectedItem = listView1.SelectedItems[0].Tag as FileItem;

            if (selectedItem != null)
            {
                fileNameLabel.Text = "FileName: " + selectedItem.Name;
                fileTypeLabel.Text = "File Type: " + selectedItem.Type;
            }
        }
    }
}