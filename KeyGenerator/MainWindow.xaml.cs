using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace KeyGenerator
{
    public partial class MainWindow : Window
    {
        // DİKKAT: Restaurant projesindeki LicenseManager.cs ile AYNI OLMALI!
        private const string SECRET_KEY = "27barca861";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string machineCode = txtMachineCode.Text.Trim();

            if (string.IsNullOrEmpty(machineCode))
            {
                MessageBox.Show("Lütfen müşteri kodunu girin.");
                return;
            }

            // Şifre Üretme Mantığı (LicenseManager ile birebir aynı)
            string rawData = machineCode + SECRET_KEY;
            string licenseKey = GetMd5Hash(rawData).Substring(0, 20).ToUpper();

            txtLicenseKey.Text = licenseKey;
        }

        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(txtLicenseKey.Text);
            MessageBox.Show("Kopyalandı!");
        }

        // Yardımcı MD5 Metodu (Diğer projeden kopyaladık)
        private string GetMd5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}