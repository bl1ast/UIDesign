using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace lab12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                if (IsSupportedFile(openFileDialog.FileName))
                {
                    SelectedFileTextBlock.Text = $"Вибраний файл: {openFileDialog.FileName}";
                }
                else
                {
                    MessageBox.Show("Цей тип файлу не підтримується!", "Помилка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void FileListBox_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effects = DragDropEffects.Copy;
            else
                e.Effects = DragDropEffects.None;

            e.Handled = true;
        }

        private void FileListBox_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effects = DragDropEffects.Copy;
            else
                e.Effects = DragDropEffects.None;

            e.Handled = true;
        }

        private void FileListBox_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            foreach (string file in files)
            {
                if (IsSupportedFile(file))
                {
                    FileListBox.Items.Add(file);
                }
                else
                {
                    MessageBox.Show($"Файл {Path.GetFileName(file)} має непідтримуваний тип!",
                        "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private bool IsSupportedFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension == ".txt" || extension == ".jpg";
        }
    }
}





