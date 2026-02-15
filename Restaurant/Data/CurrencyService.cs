using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq; // XML okumak için gerekli

namespace Restaurant
{
    public class CurrencyRates
    {
        public decimal USD { get; set; }
        public decimal EUR { get; set; }
        public decimal GBP { get; set; }
    }

    public static class CurrencyService
    {
        public static CurrencyRates GetRates()
        {
            CurrencyRates rates = new CurrencyRates();

            try
            {
                // TCMB'nin resmi günlük kur sayfası (XML)
                string url = "https://www.tcmb.gov.tr/kurlar/today.xml";
                XDocument xmlDoc = XDocument.Load(url);

                // ABD DOLARI (USD)
                string usd = xmlDoc.Descendants("Currency")
                    .FirstOrDefault(x => x.Attribute("Kod").Value == "USD")
                    ?.Element("ForexSelling").Value;

                // EURO (EUR)
                string eur = xmlDoc.Descendants("Currency")
                    .FirstOrDefault(x => x.Attribute("Kod").Value == "EUR")
                    ?.Element("ForexSelling").Value;

                // İNGİLİZ STERLİNİ (GBP)
                string gbp = xmlDoc.Descendants("Currency")
                    .FirstOrDefault(x => x.Attribute("Kod").Value == "GBP")
                    ?.Element("ForexSelling").Value;

                // String'i Decimal'a çevir (Nokta/Virgül formatına dikkat ederek)
                if (!string.IsNullOrEmpty(usd)) rates.USD = Convert.ToDecimal(usd.Replace(".", ","));
                if (!string.IsNullOrEmpty(eur)) rates.EUR = Convert.ToDecimal(eur.Replace(".", ","));
                if (!string.IsNullOrEmpty(gbp)) rates.GBP = Convert.ToDecimal(gbp.Replace(".", ","));
            }
            catch
            {
                // İnternet yoksa veya hata olursa varsayılan değerler (Program çökmesin)
                rates.USD = 0;
                rates.EUR = 0;
                rates.GBP = 0;
            }

            return rates;
        }
    }
}