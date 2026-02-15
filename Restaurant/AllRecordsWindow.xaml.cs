using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using Restaurant.Data;
using Restaurant.Models;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Restaurant
{
    public partial class AllRecordsWindow : Window
    {
        private readonly AppDbContext _context = new AppDbContext();

        public AllRecordsWindow()
        {
            InitializeComponent();
            LoadAllHistory();
        }

        // --- FİLTRELEME BUTONLARI ---
        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadAllHistory(); // Filtrelere göre yeniden yükle
        }

        private void BtnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            // Filtreleri sıfırla
            dpStartDate.SelectedDate = null;
            dpEndDate.SelectedDate = null;
            cmbFilterPayment.SelectedIndex = 0; // "Tümü" seç

            LoadAllHistory(); // Her şeyi geri getir
        }

        // --- ANA YÜKLEME METODU (FİLTRELİ) ---
        private void LoadAllHistory()
        {
            // 1. SORGUNUN TEMELİ (Henüz veritabanından çekmiyoruz, sorguyu hazırlıyoruz)
            var query = _context.Orders
                                .Include(o => o.OrderDetails)
                                .Include(o => o.Table)
                                .Where(o => o.IsPaid == true) // Temel kural: Ödenmişler
                                .AsQueryable(); // Dinamik sorgu için gerekli

            // 2. TARİH FİLTRESİ
            if (dpStartDate.SelectedDate.HasValue)
            {
                // Başlangıç tarihinin sabahı (00:00:00)
                query = query.Where(o => o.OrderDate >= dpStartDate.SelectedDate.Value);
            }

            if (dpEndDate.SelectedDate.HasValue)
            {
                // Bitiş tarihinin gecesi (23:59:59)
                DateTime endDate = dpEndDate.SelectedDate.Value.AddDays(1).AddTicks(-1);
                query = query.Where(o => o.OrderDate <= endDate);
            }

            // 3. ÖDEME TİPİ FİLTRESİ
            if (cmbFilterPayment.SelectedItem != null)
            {
                var selectedComboItem = cmbFilterPayment.SelectedItem as ComboBoxItem;
                if (selectedComboItem != null && selectedComboItem.Content != null)
                {
                    string selectedMethod = selectedComboItem.Content.ToString();

                    if (selectedMethod != "Tümü")
                    {
                        // Seçilen ödeme yöntemine göre filtrele
                        // (Contains kullanıyoruz ki parantez içi detaylar sorun olmasın)
                        query = query.Where(o => o.PaymentMethod == selectedMethod);
                    }
                }
            }

            // 4. VERİYİ ÇEK (ToList) ve LİSTELE
            var orders = query.OrderByDescending(o => o.OrderDate).ToList();
            gridOrders.ItemsSource = orders;


            // --- HESAPLAMALAR (Filtrelenmiş 'orders' listesi üzerinden yapılır) ---

            // 1. GENEL TOPLAM CİRO (Ekranda ne görüyorsak onun toplamı)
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
        }

        private void GridOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedOrder = gridOrders.SelectedItem as Order;
            if (selectedOrder != null)
            {
                gridOrderDetails.ItemsSource = selectedOrder.OrderDetails;
            }
        }

        // ==========================================
        // 1. EXCEL (CSV) OLARAK İNDİRME
        // ==========================================
        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Dosyası (*.csv)|*.csv";
            saveFileDialog.FileName = $"TumArsiv_{DateTime.Now:dd-MM-yyyy}.csv";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    StringBuilder csv = new StringBuilder();
                    csv.AppendLine("Siparis No;Tarih;Masa;Odeme Yontemi;Tutar;Indirim;Tahsilat");

                    var orders = gridOrders.ItemsSource as System.Collections.Generic.List<Order>;
                    foreach (var o in orders)
                    {
                        string line = $"{o.Id};{o.OrderDate};{o.Table?.TableName};{o.PaymentMethod};{o.TotalAmount};%{o.DiscountRate};{o.FinalAmount}";
                        csv.AppendLine(line);
                    }

                    File.WriteAllText(saveFileDialog.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show("Tüm arşiv başarıyla Excel formatında kaydedildi.", "Başarılı");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata");
                }
            }
        }

        // ==========================================
        // 2. YAZDIRMA VE PDF ÇIKTISI (GELİŞMİŞ FORMAT)
        // ==========================================
        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();

            if (printDialog.ShowDialog() == true)
            {
                FlowDocument doc = new FlowDocument();
                doc.PagePadding = new Thickness(50);
                doc.ColumnWidth = double.PositiveInfinity;
                doc.PageWidth = 793;
                doc.FontFamily = new System.Windows.Media.FontFamily("Arial");

                // BAŞLIK
                Paragraph header = new Paragraph(new Run($"TÜM ZAMANLAR SATIŞ RAPORU\nRapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}"));
                header.TextAlignment = TextAlignment.Center;
                header.FontSize = 22;
                header.FontWeight = FontWeights.Bold;
                header.Margin = new Thickness(0, 0, 0, 20);
                doc.Blocks.Add(header);

                // ÖZET TABLOSU
                System.Windows.Documents.Table summaryTable = new System.Windows.Documents.Table();
                summaryTable.CellSpacing = 5;
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(150) });
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(100) });
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(150) });
                summaryTable.Columns.Add(new TableColumn() { Width = new GridLength(100) });

                TableRowGroup sumGroup = new TableRowGroup();

                TableRow row1 = new TableRow();
                row1.Cells.Add(CreateSummaryCell("Toplam Ciro:", true));
                row1.Cells.Add(CreateSummaryCell(txtTotalRevenue.Text, true));
                row1.Cells.Add(CreateSummaryCell("Nakit Kasa:"));
                row1.Cells.Add(CreateSummaryCell(txtCashTotal.Text));
                sumGroup.Rows.Add(row1);

                TableRow row2 = new TableRow();
                row2.Cells.Add(CreateSummaryCell("Kredi Kartı:"));
                row2.Cells.Add(CreateSummaryCell(txtCreditTotal.Text));
                row2.Cells.Add(CreateSummaryCell("Multinet:"));
                row2.Cells.Add(CreateSummaryCell(txtMultinet.Text));
                sumGroup.Rows.Add(row2);

                TableRow row3 = new TableRow();
                row3.Cells.Add(CreateSummaryCell("Pluxee (Sodexo):"));
                row3.Cells.Add(CreateSummaryCell(txtPluxee.Text));
                row3.Cells.Add(CreateSummaryCell("Ticket:"));
                row3.Cells.Add(CreateSummaryCell(txtTicket.Text));
                sumGroup.Rows.Add(row3);

                TableRow row4 = new TableRow();
                row4.Cells.Add(CreateSummaryCell("Setcard:"));
                row4.Cells.Add(CreateSummaryCell(txtSetcard.Text));
                row4.Cells.Add(CreateSummaryCell("Metropol:"));
                row4.Cells.Add(CreateSummaryCell(txtMetropol.Text));
                sumGroup.Rows.Add(row4);

                TableRow row5 = new TableRow();
                row5.Cells.Add(CreateSummaryCell("Diğer:"));
                row5.Cells.Add(CreateSummaryCell(txtOther.Text));


                summaryTable.RowGroups.Add(sumGroup);
                doc.Blocks.Add(summaryTable);

                doc.Blocks.Add(new Paragraph(new Run("\nDETAYLI LİSTE")) { FontWeight = FontWeights.Bold, Margin = new Thickness(0, 20, 0, 5) });

                // DETAYLI TABLO
                System.Windows.Documents.Table table = new System.Windows.Documents.Table();
                table.CellSpacing = 0;
                table.BorderThickness = new Thickness(0.5);
                table.BorderBrush = System.Windows.Media.Brushes.Gray;

                table.Columns.Add(new TableColumn() { Width = new GridLength(60) });
                table.Columns.Add(new TableColumn() { Width = new GridLength(110) });
                table.Columns.Add(new TableColumn() { Width = new GridLength(80) });
                table.Columns.Add(new TableColumn() { Width = new GridLength(160) });
                table.Columns.Add(new TableColumn() { Width = new GridLength(80) });
                table.Columns.Add(new TableColumn() { Width = new GridLength(60) });
                table.Columns.Add(new TableColumn() { Width = new GridLength(90) });

                TableRowGroup headerGroup = new TableRowGroup();
                TableRow headerRow = new TableRow();
                headerRow.Background = System.Windows.Media.Brushes.LightGray;
                headerRow.Cells.Add(CreateCell("No", true));
                headerRow.Cells.Add(CreateCell("Tarih", true));
                headerRow.Cells.Add(CreateCell("Masa", true));
                headerRow.Cells.Add(CreateCell("Ödeme", true));
                headerRow.Cells.Add(CreateCell("Tutar", true, TextAlignment.Right));
                headerRow.Cells.Add(CreateCell("İnd.", true));
                headerRow.Cells.Add(CreateCell("Tahsilat", true, TextAlignment.Right));
                headerGroup.Rows.Add(headerRow);
                table.RowGroups.Add(headerGroup);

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
                    row.Cells.Add(CreateCell(o.PaymentMethod ?? "-"));
                    row.Cells.Add(CreateCell($"{hamTutar:C0}", false, TextAlignment.Right));
                    row.Cells.Add(CreateCell(o.DiscountRate > 0 ? $"%{o.DiscountRate}" : "-", false, TextAlignment.Center));
                    row.Cells.Add(CreateCell($"{netTutar:C2}", true, TextAlignment.Right));

                    dataGroup.Rows.Add(row);
                }
                table.RowGroups.Add(dataGroup);
                doc.Blocks.Add(table);

                printDialog.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Tum Arsiv");
            }
        }

        // --- YARDIMCI METOTLAR ---
        private TableCell CreateCell(string text, bool isBold = false, TextAlignment align = TextAlignment.Left)
        {
            Run run = new Run(text);
            if (isBold) run.FontWeight = FontWeights.Bold;

            Paragraph p = new Paragraph(run);
            p.TextAlignment = align;
            p.Margin = new Thickness(5);

            return new TableCell(p)
            {
                BorderThickness = new Thickness(0, 0, 0, 1),
                BorderBrush = System.Windows.Media.Brushes.LightGray
            };
        }

        private TableCell CreateSummaryCell(string text, bool isBold = false)
        {
            Run run = new Run(text);
            if (isBold) run.FontWeight = FontWeights.Bold;
            Paragraph p = new Paragraph(run) { Margin = new Thickness(2) };
            return new TableCell(p);
        }
    }
}