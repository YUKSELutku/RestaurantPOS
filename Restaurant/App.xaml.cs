using Restaurant.Data;
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace Restaurant
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                base.OnStartup(e);

                // 1. Veritabanı Kontrolü (Otomatik Oluşturma)
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                }

                // 2. Lisans Kontrolü
                bool isLicensed = false;

                // ORTAK YOL: Belgelerim\Restaurant
                string folderPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                string licensePath = System.IO.Path.Combine(folderPath, "Restaurant", "license.key");

                if (File.Exists(licensePath))
                {
                    string savedKey = File.ReadAllText(licensePath).Trim();
                    if (LicenseManager.IsLicenseValid(savedKey))
                    {
                        isLicensed = true;
                    }
                }

                // 3. Pencere Açma
                if (isLicensed)
                {
                    TableWindow tableWindow = new TableWindow();
                    tableWindow.Show();
                }
                else
                {
                    LicenseWindow licenseWindow = new LicenseWindow();
                    licenseWindow.Show();
                }

                // 4. Dil Ayarları
                var cultureInfo = new CultureInfo("tr-TR");
                Thread.CurrentThread.CurrentCulture = cultureInfo;
                Thread.CurrentThread.CurrentUICulture = cultureInfo;

                FrameworkElement.LanguageProperty.OverrideMetadata(
                    typeof(FrameworkElement),
                    new FrameworkPropertyMetadata(
                        System.Windows.Markup.XmlLanguage.GetLanguage(cultureInfo.IetfLanguageTag)));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uygulama başlatılırken kritik bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}