using Microsoft.EntityFrameworkCore; // Required for .Include() method!
using Microsoft.Win32;
using Restaurant.Data;
using Restaurant.Models; // Models namespace
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;


namespace Restaurant
{
    public partial class HistoryWindow : Window
    {
        private readonly AppDbContext _context = new AppDbContext();

        public HistoryWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        // --- FİLTRELEME BUTONLARI ---
        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders(); // Filtrelere göre listeyi yenile
        }

        private void BtnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            // Filtreleri temizle
            dpStartDate.SelectedDate = null;
            dpEndDate.SelectedDate = null;
            cmbFilterPayment.SelectedIndex = 0; // "Tümü" seç

            LoadOrders(); // Varsayılan haliyle yükle
        }

        // --- ANA YÜKLEME METODU (GÜNCELLENMİŞ) ---
        private void LoadOrders()
        {
            // 1. TEMEL SORGULAR (Veritabanı Hazırlığı)
            // HistoryWindow kuralı: Sadece Bugün ve Günü Kapatılmamış (IsDayClosed=false) kayıtlar.
            var query = _context.Orders
                                .Include(o => o.OrderDetails)
                                .Include(o => o.Table)
                                .Where(o => o.IsPaid == true
                                            && o.IsDayClosed == false)
                                .AsQueryable(); // Sorguyu dinamik hale getiriyoruz

            // 2. TARİH FİLTRESİ (Eğer kullanıcı saat aralığı bakmak isterse)
            if (dpStartDate.SelectedDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= dpStartDate.SelectedDate.Value);
            }

            if (dpEndDate.SelectedDate.HasValue)
            {
                DateTime endDate = dpEndDate.SelectedDate.Value.AddDays(1).AddTicks(-1);
                query = query.Where(o => o.OrderDate <= endDate);
            }

            // 3. ÖDEME TİPİ FİLTRESİ
            if (cmbFilterPayment.SelectedItem != null)
            {
                var selectedItem = cmbFilterPayment.SelectedItem as ComboBoxItem;
                if (selectedItem != null && selectedItem.Content != null)
                {
                    string selectedMethod = selectedItem.Content.ToString();

                    if (selectedMethod != "Tümü")
                    {
                        // "Yemek Kartı (Multinet)" gibi içerikleri yakalamak için Contains kullanıyoruz
                        // Ama Nakit ve Kredi Kartı için de çalışır.
                        query = query.Where(o => o.PaymentMethod == selectedMethod);
                    }
                }
            }

            // 4. VERİYİ ÇEK VE LİSTELE
            var orders = query.OrderByDescending(o => o.OrderDate).ToList();
            gridOrders.ItemsSource = orders;


            // --- HESAPLAMALAR (Filtrelenmiş 'orders' listesi üzerinden) ---

            // 1. GENEL TOPLAM CİRO
            decimal totalRevenue = orders.Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            // 2. ANA KASALAR
            decimal cashTotal = orders.Where(o => o.PaymentMethod == "Nakit")
                                      .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            decimal creditTotal = orders.Where(o => o.PaymentMethod == "Kredi Kartı")
                                        .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            // 3. YEMEK KARTLARI
            decimal multinet = orders.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Multinet"))
                                     .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            decimal pluxee = orders.Where(o => o.PaymentMethod != null && (o.PaymentMethod.Contains("Pluxee") || o.PaymentMethod.Contains("Sodexo")))
                                   .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            decimal ticket = orders.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Ticket"))
                                   .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            decimal setcard = orders.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Setcard"))
                                    .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            decimal metropol = orders.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Metropol"))
                                     .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);

            decimal other = orders.Where(o => o.PaymentMethod != null && o.PaymentMethod.Contains("Diğer"))
                                  .Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount);


            // --- EKRANA YAZDIR ---
            if (txtTotalRevenue != null) txtTotalRevenue.Text = $"{totalRevenue:C2}";
            if (txtCashTotal != null) txtCashTotal.Text = $"{cashTotal:C2}";
            if (txtCreditTotal != null) txtCreditTotal.Text = $"{creditTotal:C2}";

            if (txtMultinet != null) txtMultinet.Text = $"{multinet:C2}";
            if (txtPluxee != null) txtPluxee.Text = $"{pluxee:C2}";
            if (txtTicket != null) txtTicket.Text = $"{ticket:C2}";
            if (txtSetcard != null) txtSetcard.Text = $"{setcard:C2}";
            if (txtMetropol != null) txtMetropol.Text = $"{metropol:C2}";
            if (txtOther != null) txtOther.Text = $"{other:C2}";

            // Seçim olayını bağla
            gridOrders.SelectionChanged += GridOrders_SelectionChanged;
        }

        private void GridOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Get selected order
            var selectedOrder = gridOrders.SelectedItem as Order;

            if (selectedOrder != null)
            {
                // Show details of the selected order in the right grid
                gridOrderDetails.ItemsSource = selectedOrder.OrderDetails;
            }
        }

        private void gridOrders_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }

        private void gridOrderDetails_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        // ==========================================
        // 1. EXCEL (CSV) OLARAK İNDİRME
        // ==========================================
        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            // Kaydetme penceresini aç
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Dosyası (*.csv)|*.csv";
            saveFileDialog.FileName = $"SatisRaporu_{DateTime.Now:dd-MM-yyyy}.csv";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    // CSV içeriğini oluştur (Excel'in anlayacağı format)
                    StringBuilder csv = new StringBuilder();

                    // Başlıklar
                    csv.AppendLine("Siparis No;Tarih;Masa;Odeme Yontemi;Tutar;Indirim;Tahsilat");

                    // Satırlar
                    var orders = gridOrders.ItemsSource as System.Collections.Generic.List<Order>;
                    foreach (var o in orders)
                    {
                        // Excel'in Türkçe karakter ve sayı formatını anlaması için ";" kullanıyoruz
                        string line = $"{o.Id};{o.OrderDate};{o.Table?.TableName};{o.PaymentMethod};{o.TotalAmount};%{o.DiscountRate};{o.FinalAmount}";
                        csv.AppendLine(line);
                    }

                    // Dosyayı kaydet (Türkçe karakter sorunu olmasın diye UTF8-BOM kullanıyoruz)
                    File.WriteAllText(saveFileDialog.FileName, csv.ToString(), Encoding.UTF8);

                    MessageBox.Show("Rapor başarıyla Excel formatında kaydedildi.", "Başarılı");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata");
                }
            }
        }

        // ==========================================
        // 2. YAZDIRMA VE PDF ÇIKTISI
        // ==========================================
        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();

            if (printDialog.ShowDialog() == true)
            {
                // 1. SAYFA AYARLARI (A4 Formatı)
                FlowDocument doc = new FlowDocument();
                doc.PagePadding = new Thickness(50); // Kenar boşlukları
                doc.ColumnWidth = double.PositiveInfinity; // Sütunlara bölmeyi engelle (Tek parça olsun)
                doc.PageWidth = 793; // A4 Genişliği (Standart)
                doc.FontFamily = new System.Windows.Media.FontFamily("Arial");

                // 2. BAŞLIK
                Paragraph header = new Paragraph(new Run($"GÜNLÜK SATIŞ RAPORU\nTarih: {DateTime.Now:dd.MM.yyyy HH:mm}"));
                header.TextAlignment = TextAlignment.Center;
                header.FontSize = 22;
                header.FontWeight = FontWeights.Bold;
                header.Margin = new Thickness(0, 0, 0, 20);
                doc.Blocks.Add(header);

                // 3. ÖZET BİLGİLER (Kutucuk Görünümü)
                // Tüm ödeme tiplerini buraya ekliyoruz
                Section summarySection = new Section();
                Paragraph summaryTitle = new Paragraph(new Run("ÖZET TABLOSU")) { FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Left, FontSize = 14 };
                summarySection.Blocks.Add(summaryTitle);

                // Özet Tablosu (Küçük bir tablo oluşturuyoruz ki düzgün dursun)
                System.Windows.Documents.Table summaryTable = new System.Windows.Documents.Table();
                summaryTable.CellSpacing = 5;
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(150) }); // Başlık
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(100) }); // Tutar
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(150) }); // Başlık
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(100) }); // Tutar

                TableRowGroup sumGroup = new TableRowGroup();

                // Satır 1: Ciro ve Nakit
                TableRow row1 = new TableRow();
                row1.Cells.Add(CreateSummaryCell("Toplam Ciro:", true));
                row1.Cells.Add(CreateSummaryCell(txtTotalRevenue.Text, true)); // Kalın
                row1.Cells.Add(CreateSummaryCell("Nakit Kasa:"));
                row1.Cells.Add(CreateSummaryCell(txtCashTotal.Text));
                sumGroup.Rows.Add(row1);

                // Satır 2: Kredi Kartı ve Multinet
                TableRow row2 = new TableRow();
                row2.Cells.Add(CreateSummaryCell("Kredi Kartı:"));
                row2.Cells.Add(CreateSummaryCell(txtCreditTotal.Text));
                row2.Cells.Add(CreateSummaryCell("Multinet:"));
                row2.Cells.Add(CreateSummaryCell(txtMultinet.Text));
                sumGroup.Rows.Add(row2);

                // Satır 3: Pluxee ve Ticket
                TableRow row3 = new TableRow();
                row3.Cells.Add(CreateSummaryCell("Pluxee (Sodexo):"));
                row3.Cells.Add(CreateSummaryCell(txtPluxee.Text));
                row3.Cells.Add(CreateSummaryCell("Ticket:"));
                row3.Cells.Add(CreateSummaryCell(txtTicket.Text));
                sumGroup.Rows.Add(row3);

                // Satır 4: Setcard ve Metropol
                TableRow row4 = new TableRow();
                row4.Cells.Add(CreateSummaryCell("Setcard:"));
                row4.Cells.Add(CreateSummaryCell(txtSetcard.Text));
                row4.Cells.Add(CreateSummaryCell("Metropol:"));
                row4.Cells.Add(CreateSummaryCell(txtMetropol.Text));
                sumGroup.Rows.Add(row4);

                // Satır 5: Diğer
                TableRow row5 = new TableRow();
                row5.Cells.Add(CreateSummaryCell("Diğer:"));
                row5.Cells.Add(CreateSummaryCell(txtOther.Text));
                sumGroup.Rows.Add(row5);

                summaryTable.RowGroups.Add(sumGroup);
                summarySection.Blocks.Add(summaryTable);
                doc.Blocks.Add(summarySection);

                // Araya Boşluk
                doc.Blocks.Add(new Paragraph(new Run("\nDETAYLI SİPARİŞ LİSTESİ")) { FontWeight = FontWeights.Bold, Margin = new Thickness(0, 20, 0, 5) });

                // 4. DETAYLI TABLO (Genişlikler Ayarlandı)
                System.Windows.Documents.Table table = new System.Windows.Documents.Table();
                table.CellSpacing = 0;
                table.BorderThickness = new Thickness(0.5);
                table.BorderBrush = System.Windows.Media.Brushes.Gray;

                // Sütun Genişliklerini A4'e Göre Ayarladık (Toplam ~700px)
                table.Columns.Add(new TableColumn() { Width = new GridLength(60) });  // No
                table.Columns.Add(new TableColumn() { Width = new GridLength(110) }); // Tarih
                table.Columns.Add(new TableColumn() { Width = new GridLength(80) });  // Masa
                table.Columns.Add(new TableColumn() { Width = new GridLength(160) }); // Ödeme Tipi (Genişletildi!)
                table.Columns.Add(new TableColumn() { Width = new GridLength(80) });  // Tutar (Sağa Yaslı)
                table.Columns.Add(new TableColumn() { Width = new GridLength(60) });  // İndirim
                table.Columns.Add(new TableColumn() { Width = new GridLength(90) });  // Tahsilat (Sağa Yaslı)

                // Tablo Başlığı
                TableRowGroup headerGroup = new TableRowGroup();
                TableRow headerRow = new TableRow();
                headerRow.Background = System.Windows.Media.Brushes.LightGray;
                headerRow.Cells.Add(CreateCell("No", true));
                headerRow.Cells.Add(CreateCell("Tarih", true));
                headerRow.Cells.Add(CreateCell("Masa", true));
                headerRow.Cells.Add(CreateCell("Ödeme Yöntemi", true));
                headerRow.Cells.Add(CreateCell("Tutar", true, TextAlignment.Right));
                headerRow.Cells.Add(CreateCell("İnd.", true));
                headerRow.Cells.Add(CreateCell("Tahsilat", true, TextAlignment.Right));
                headerGroup.Rows.Add(headerRow);
                table.RowGroups.Add(headerGroup);

                // Veriler
                TableRowGroup dataGroup = new TableRowGroup();
                var orders = gridOrders.ItemsSource as System.Collections.Generic.List<Order>;

                foreach (var o in orders)
                {
                    TableRow row = new TableRow();
                    decimal hamTutar = o.TotalAmount;
                    decimal netTutar = o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount;

                    row.Cells.Add(CreateCell(o.Id.ToString()));
                    row.Cells.Add(CreateCell(o.OrderDate.ToString("dd.MM HH:mm")));
                    row.Cells.Add(CreateCell(o.Table?.TableName ?? "-"));
                    row.Cells.Add(CreateCell(o.PaymentMethod ?? "-")); // Artık sığacak
                    row.Cells.Add(CreateCell($"{hamTutar:C0}", false, TextAlignment.Right));
                    row.Cells.Add(CreateCell(o.DiscountRate > 0 ? $"%{o.DiscountRate}" : "-", false, TextAlignment.Center));
                    row.Cells.Add(CreateCell($"{netTutar:C2}", true, TextAlignment.Right)); // Net tutar kalın

                    dataGroup.Rows.Add(row);
                }
                table.RowGroups.Add(dataGroup);
                doc.Blocks.Add(table);

                // Yazdır
                printDialog.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Satis Raporu");
            }
        }

        // --- YARDIMCI METOTLAR (Class içine ekleyin) ---

        // 1. Standart Tablo Hücresi (Hizalama Özellikli)
        private TableCell CreateCell(string text, bool isBold = false, TextAlignment align = TextAlignment.Left)
        {
            Run run = new Run(text);
            if (isBold) run.FontWeight = FontWeights.Bold;

            Paragraph p = new Paragraph(run);
            p.TextAlignment = align; // Sağa/Sola yaslama ayarı burada yapılıyor
            p.Margin = new Thickness(5);

            return new TableCell(p)
            {
                BorderThickness = new Thickness(0, 0, 0, 1),
                BorderBrush = System.Windows.Media.Brushes.LightGray
            };
        }

        // 2. Özet Tablosu Hücresi (Kenarlıksız)
        private TableCell CreateSummaryCell(string text, bool isBold = false)
        {
            Run run = new Run(text);
            if (isBold) run.FontWeight = FontWeights.Bold;

            Paragraph p = new Paragraph(run);
            p.Margin = new Thickness(2);

            return new TableCell(p);
        }

        // Tablo hücresi oluşturmak için yardımcı metot


        // ==========================================
        // 3. GEÇMİŞİ TEMİZLEME
        // ==========================================
        private void BtnClearHistory_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Günü kapatmak ve ekranı temizlemek istiyor musunuz?\n(Veriler silinmez, Genel Rapora aktarılır.)",
                "Gün Sonu İşlemi",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Ekrandaki (Bugünün) siparişlerini bul
                var dailyOrders = gridOrders.ItemsSource as System.Collections.Generic.List<Order>;

                if (dailyOrders != null)
                {
                    foreach (var order in dailyOrders)
                    {
                        order.IsDayClosed = true; // "Artık günlük listede görünme" diye işaretle
                    }

                    _context.SaveChanges(); // Kaydet
                    LoadOrders(); // Listeyi yenile (Ekran boşalacak)

                    MessageBox.Show("Gün başarıyla kapatıldı. Kasa sıfırlandı.", "Bilgi");
                }
            }
        }
    }
}