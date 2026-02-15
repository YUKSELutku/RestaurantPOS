using System;
using System.Management; // NuGet'ten yüklediğimiz kütüphane
using System.Security.Cryptography;
using System.Text;

namespace Restaurant
{
    public static class LicenseManager
    {
        // GİZLİ ŞİFRELEME ANAHTARI (Bunu sadece siz biliyorsunuz)
        // Bu kelimeyi değiştirin ve kimseyle paylaşmayın!
        private const string SECRET_KEY = "27barca861";

        // 1. Bilgisayarın Eşsiz Donanım Numarasını Okur
        public static string GetMachineCode()
        {
            string cpuId = "";
            string hddId = "";

            try
            {
                // İşlemci ID'sini Çek
                ManagementObjectSearcher mbs = new ManagementObjectSearcher("Select ProcessorId From Win32_Processor");
                foreach (ManagementObject mo in mbs.Get())
                {
                    cpuId = mo["ProcessorId"]?.ToString() ?? "CPU_NULL";
                    break;
                }

                // Anakart Seri Numarasını Çek (Disk yerine Anakart daha güvenilirdir)
                ManagementObjectSearcher mbs2 = new ManagementObjectSearcher("Select SerialNumber From Win32_BaseBoard");
                foreach (ManagementObject mo in mbs2.Get())
                {
                    hddId = mo["SerialNumber"]?.ToString() ?? "BOARD_NULL";
                    break;
                }
            }
            catch
            {
                // Okuyamazsa varsayılan bir değer ata (Hata vermesin)
                cpuId = "UNKNOWN_CPU";
                hddId = "UNKNOWN_BOARD";
            }

            // İkisini birleştirip temiz bir kod üret
            return GetMd5Hash(cpuId + hddId).Substring(0, 16).ToUpper();
        }

        // 2. Makine Koduna Karşılık Gelen Doğru Lisans Anahtarını Üretir
        // (Bu metodun aynısını kendi bilgisayarınızdaki "Key Generator" uygulamasında kullanacaksınız)
        public static string GenerateValidLicense(string machineCode)
        {
            // Makine Kodu + Gizli Kelime = Lisans Anahtarı
            string rawData = machineCode + SECRET_KEY;
            return GetMd5Hash(rawData).Substring(0, 20).ToUpper(); // 20 Haneli Lisans
        }

        // 3. Girilen Anahtar Doğru mu?
        public static bool IsLicenseValid(string userEnteredKey)
        {
            string currentMachineCode = GetMachineCode();
            string expectedKey = GenerateValidLicense(currentMachineCode);

            return userEnteredKey == expectedKey;
        }

        // Yardımcı: MD5 Şifreleme Metodu
        private static string GetMd5Hash(string input)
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