using System.IO;
using System.Windows;

namespace Restaurant
{
    public partial class LicenseWindow : Window
    {
        public LicenseWindow()
        {
            InitializeComponent();
            txtMachineCode.Text = LicenseManager.GetMachineCode();
        }

        private void BtnActivate_Click(object sender, RoutedEventArgs e)
        {
            string enteredKey = txtLicenseKey.Text.Trim();

            // 1. ÖNCE KONTROL ET
            if (LicenseManager.IsLicenseValid(enteredKey))
            {
                // 2. Lisans Geçerliyse Kaydet
                try
                {
                    string folderPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);

                    // Klasör Adı: Restaurant
                    string appFolder = System.IO.Path.Combine(folderPath, "Restaurant");

                    // Klasör yoksa oluştur
                    if (!System.IO.Directory.Exists(appFolder))
                        System.IO.Directory.CreateDirectory(appFolder);

                    string licensePath = System.IO.Path.Combine(appFolder, "license.key");

                    // Doğru anahtarı dosyaya yaz
                    File.WriteAllText(licensePath, enteredKey);

                    MessageBox.Show("Lisans başarıyla doğrulandı! Hoş geldiniz.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);

                    // 3. Ana Ekranı Aç
                    TableWindow mainWin = new TableWindow();
                    mainWin.Show();
                    this.Close();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Lisans dosyası kaydedilemedi: " + ex.Message, "Hata");
                }
            }
            else
            {
                MessageBox.Show("Hatalı Lisans Anahtarı! Lütfen kontrol ediniz.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}