using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using Forms = System.Windows.Forms;

namespace SimpleAntivirus
{
    public partial class MainWindow : Window
    {
        
        private readonly List<string> _virusDatabase = new List<string>
        {
            "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", 
            "cf83e1357eefb8bdf1542850d66d8007d620e4050b5715dc83f4a921d36ce9ce", 
            "44d88612fea8a8f36de82e1278abb02f" 
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        
        private async void BtnSelectFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            System.Windows.Forms.DialogResult result = dialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                string folderPath = dialog.SelectedPath;
                TxtSelectedPath.Text = folderPath;
                StatusListBox.Items.Clear();
                ScanProgressBar.Value = 0;

                await StartFolderScan(folderPath);
            }
        }

        
        private async Task StartFolderScan(string path)
        {
            try
            {
                string[] files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
                int totalFiles = files.Length;
                int scannedFiles = 0;

                TxtStatus.Text = $"{totalFiles} dosya taranıyor...";

                foreach (string file in files)
                {
                    
                    string fileHash = await Task.Run(() => GetFileHash(file));

                    if (_virusDatabase.Contains(fileHash))
                    {
                        StatusListBox.Items.Add($"⚠️ TEHDİT: {Path.GetFileName(file)} (Hash: {fileHash})");
                    }
                    else
                    {
                      
                    }

                    scannedFiles++;
                    ScanProgressBar.Value = (double)scannedFiles / totalFiles * 100;
                }
                System.Windows.MessageBox.Show("Tarama Tamamlandı.");

                
                System.Windows.MessageBox.Show($"Tarama bitti! {totalFiles} dosya kontrol edildi.");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        
        private string GetFileHash(string filePath)
        {
            try
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    using (FileStream stream = File.OpenRead(filePath))
                    {
                        byte[] hashBytes = sha256.ComputeHash(stream);
                        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                    }
                }
            }
            catch
            {
                return "HATA";
            }
        }
    }
}