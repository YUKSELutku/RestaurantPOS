using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Restaurant
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _context = new AppDbContext();

        // In-memory basket list
        private List<BasketItem> _basketItems = new List<BasketItem>();
        private CurrencyRates _dailyRates;

        // Store current table ID
        private int _currentTableId;

        // Constructor now requires Table ID and Name
        public MainWindow(int tableId, string tableName)
        {
            InitializeComponent();

            _currentTableId = tableId;

            // Set the Title (Ensure you named your TextBlock 'txtTableTitle' in XAML)
            // If you didn't name it yet, just use: this.Title = tableName;
            txtMasaBaslik.Text = tableName; // Assuming x:Name="txtTableTitle" in XAML

            LoadCategories();
            LoadExistingOrders();
            _dailyRates = CurrencyService.GetRates();
        }
        private void LoadExistingOrders()
        {
            // Bu masa için "Ödenmemiş" (IsPaid = false) siparişleri ve detaylarını çek
            var openOrders = _context.Orders
                                     .Include(o => o.OrderDetails)
                                     .Where(o => o.TableId == _currentTableId && o.IsPaid == false)
                                     .ToList();

            foreach (var order in openOrders)
            {
                foreach (var detail in order.OrderDetails)
                {
                    // Sepete ekle ama "IsAlreadySaved = true" olarak işaretle
                    _basketItems.Add(new BasketItem
                    {
                        ProductId = detail.ProductId,
                        ProductName = detail.ProductName,
                        UnitPrice = detail.UnitPrice,
                        Quantity = detail.Quantity,
                        IsAlreadySaved = true // ÖNEMLİ: Bu zaten kaydedildi, tekrar kaydetme!
                    });
                }
            }

            UpdateBasketUI();
        }
        private void LoadCategories()
        {
            var categories = _context.Categories.ToList();
            lstCategories.ItemsSource = categories;
            lstCategories.DisplayMemberPath = "Name";
            lstCategories.SelectionChanged += CategoryList_SelectionChanged;
        }

        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCategory = lstCategories.SelectedItem as Category;
            if (selectedCategory != null)
            {
                LoadProducts(selectedCategory.Id);
            }
        }

        private void LoadProducts(int categoryId)
        {
            wpProducts.Children.Clear();

            var products = _context.Products.Where(p => p.CategoryId == categoryId).ToList();

            // 1. Stok takibi ayarını kontrol et
            bool isStockTrackingOn = false;
            var setting = _context.AppSettings.FirstOrDefault(x => x.Key == "IsStockTrackingEnabled");
            if (setting != null)
            {
                isStockTrackingOn = bool.Parse(setting.Value);
            }

            foreach (var product in products)
            {
                Button btn = new Button();

                // İçerik (Eğer takip açıksa stoğu da yaz)
                string contentText = $"{product.Name}\n{product.Price:C2}";
                if (isStockTrackingOn)
                {
                    contentText += $"\n(Stok: {product.StockQuantity})";
                }
                btn.Content = contentText;

                // Görünüm
                btn.Width = 140;
                btn.Height = 100;
                btn.Margin = new Thickness(5);
                btn.FontSize = 14;
                btn.FontWeight = FontWeights.Bold;
                btn.Tag = product;

                // --- KRİTİK KONTROL ---
                if (isStockTrackingOn)
                {
                    if (product.StockQuantity > 0)
                    {
                        btn.Background = Brushes.LightBlue;
                        btn.Click += ProductBtn_Click; // Tıklanabilir
                    }
                    else
                    {
                        // Stok BİTMİŞ
                        btn.Background = Brushes.Gray;     // Gri yap
                        btn.Foreground = Brushes.DarkGray; // Yazıyı silik yap
                        btn.IsEnabled = false;             // Tıklanamaz yap
                        btn.Content += "\n[TÜKENDİ]";
                    }
                }
                else
                {
                    // Takip KAPALI (Her zaman satış var)
                    btn.Background = Brushes.LightBlue;
                    btn.Click += ProductBtn_Click;
                }

                wpProducts.Children.Add(btn);
            }
        }

        // --- ADD PRODUCT TO BASKET ---
        private void ProductBtn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Product product = btn.Tag as Product;

            AddOrUpdateItem(product, 1);
        }

        // --- HANDLE INCREASE (+) BUTTON IN GRID ---
        private void BtnIncrease_Click(object sender, RoutedEventArgs e)
        {
            // Get the item bound to this row
            var button = sender as Button;
            var item = button.DataContext as BasketItem;

            if (item != null)
            {
                item.Quantity++;
                UpdateBasketUI();
            }
        }

        // --- HANDLE DECREASE (-) BUTTON IN GRID ---
        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button.DataContext as BasketItem;

            if (item != null)
            {
                item.Quantity--;

                // If quantity drops to 0, remove it from the list
                if (item.Quantity <= 0)
                {
                    _basketItems.Remove(item);
                }

                UpdateBasketUI();
            }
        }

        //Helper Method to add items safely
        private void AddOrUpdateItem(Product product, int quantity)
        {
            // DÜZELTME: Sadece ürün ID'sine değil, aynı zamanda "Kaydedilmemiş" (Yeni) olup olmadığına bakıyoruz.
            var existingUnsavedItem = _basketItems.FirstOrDefault(x => x.ProductId == product.Id && x.IsAlreadySaved == false);

            if (existingUnsavedItem != null)
            {
                // Eğer listede henüz mutfağa gönderilmemiş taze bir satır varsa, onun adedini artır.
                existingUnsavedItem.Quantity += quantity;
            }
            else
            {
                // Eğer listede hiç yoksa VEYA var olanların hepsi eskiyse (IsAlreadySaved=true),
                // Yeni bir satır oluştur.
                _basketItems.Add(new BasketItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity,
                    IsAlreadySaved = false // Bu yeni, kaydedilmeyi bekliyor
                });
            }

            UpdateBasketUI();
        }

        private void UpdateBasketUI()
        {
            // Refresh DataGrid
            gridBasket.ItemsSource = null;
            gridBasket.ItemsSource = _basketItems;

            // Calculate Total
            CalculateTotals();
        }
        // --- SİPARİŞİ TAMAMLA VE KAYDET ---
        // --- ORTAK METOT: Siparişi Veritabanına Kaydeder ---
        private void SaveOrder(bool closeTable)
        {
            // 1. YENİ EKLENEN (KAYDEDİLMEMİŞ) ÜRÜNLERİ BUL
            var newItems = _basketItems.Where(x => x.IsAlreadySaved == false).ToList();

            // Sadece sipariş ekleniyorsa ve yeni ürün yoksa uyarı ver
            if (!closeTable && newItems.Count == 0)
            {
                MessageBox.Show("Yeni eklenecek ürün yok.", "Bilgi");
                return;
            }

            // ========================================================================
            // [DÜZELTME] STOK DÜŞME İŞLEMİNİ EN BAŞA ALDIK
            // ========================================================================
            // Önce ayara bak: Stok takibi açık mı?
            var setting = _context.AppSettings.FirstOrDefault(x => x.Key == "IsStockTrackingEnabled");
            bool isStockOn = setting != null && bool.Parse(setting.Value);

            if (isStockOn)
            {
                foreach (var item in newItems)
                {
                    var productInDb = _context.Products.Find(item.ProductId);
                    if (productInDb != null)
                    {
                        // Stoğu düş
                        productInDb.StockQuantity -= item.Quantity;

                        // Eksiye düşerse 0 yap (Güvenlik)
                        if (productInDb.StockQuantity < 0) productInDb.StockQuantity = 0;
                    }
                }
            }
            // ========================================================================


            // 2. SİPARİŞ FİŞİ OLUŞTUR VEYA MEVCUDU BUL
            Order currentOrder = _context.Orders
                                         .Include(o => o.OrderDetails)
                                         .FirstOrDefault(o => o.TableId == _currentTableId && o.IsPaid == false);

            if (currentOrder == null)
            {
                currentOrder = new Order
                {
                    TableId = _currentTableId,
                    OrderDate = System.DateTime.Now,
                    IsPaid = false,
                    OrderDetails = new List<OrderDetail>(),
                    TotalAmount = 0
                };
                _context.Orders.Add(currentOrder);
            }

            // 3. YENİ ÜRÜNLERİ SİPARİŞE EKLE
            foreach (var item in newItems)
            {
                currentOrder.OrderDetails.Add(new OrderDetail
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                });

                // DİKKAT: Bunu stok işleminden SONRA yapıyoruz (Artık doğru)
                item.IsAlreadySaved = true;
            }

            // 4. TOPLAM HESAPLAMA VE İNDİRİM
            currentOrder.TotalAmount = _basketItems.Sum(x => x.TotalPrice);

            double.TryParse(txtDiscountRate.Text, out double rate);
            currentOrder.DiscountRate = rate;

            decimal discountAmt = currentOrder.TotalAmount * (decimal)(rate / 100);
            currentOrder.FinalAmount = currentOrder.TotalAmount - discountAmt;


            // 5. MASA VE ÖDEME DURUMU
            var table = _context.Tables.Find(_currentTableId);

            if (closeTable)
            {
                // --- HESAP KAPATILIYOR ---

                // Ödenecek tutarı belirle
                decimal amountToPay = currentOrder.FinalAmount > 0 ? currentOrder.FinalAmount : currentOrder.TotalAmount;

                // Ödeme penceresini aç
                PaymentWindow payWin = new PaymentWindow(amountToPay);
                bool? result = payWin.ShowDialog();

                if (result == true)
                {
                    currentOrder.PaymentMethod = payWin.SelectedPaymentMethod;
                    currentOrder.IsPaid = true;
                    currentOrder.OrderDate = System.DateTime.Now;

                    if (table != null) table.IsOccupied = false;

                    PrintReceipt(currentOrder); // Fiş Yazdır

                    MessageBox.Show($"Ödeme ({payWin.SelectedPaymentMethod}) alındı. Masa kapatıldı.", "Bilgi");
                }
                else
                {
                    return; // İptal edilirse kaydetme
                }
            }
            else
            {
                // --- SADECE SİPARİŞ EKLENİYOR ---
                if (table != null) table.IsOccupied = true;
                MessageBox.Show("Sipariş mutfağa iletildi.", "Başarılı");
            }

            // 6. KAYDET
            _context.SaveChanges();

            // 7. EKRANI KAPAT
            TableWindow tableWindow = new TableWindow();
            tableWindow.Show();
            this.Close();
        }

        // 1. BUTON: SADECE SİPARİŞ EKLE (Masa Kırmızı Kalır)
        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            SaveOrder(false); // closeTable = false (Masa kapanmasın)
        }

        // 2. BUTON: ÖDEME AL (Masa Yeşil Olur)
        private void BtnCloseTable_Click(object sender, RoutedEventArgs e)
        {         
            SaveOrder(true); // closeTable = true (Masa kapansın)
        }
        // --- GERİ BUTONU (BACK BUTTON) ---
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            // Eğer sepette henüz kaydedilmemiş ürünler varsa, uyarı vermek iyi olabilir
            // Ama "Yanlış Masaya Bastım" senaryosu olduğu için direkt çıkmak daha pratiktir.

            TableWindow tableWindow = new TableWindow();
            tableWindow.Show();
            this.Close(); // Sipariş ekranını kapat
        }
        private void CalculateTotals()
        {
            // 1. Sepetteki ürünlerin ham toplamı
            decimal subTotal = _basketItems.Sum(x => x.TotalPrice);

            // 2. İndirim oranını kutudan al (Sayı mı diye kontrol et)
            if (!double.TryParse(txtDiscountRate.Text, out double discountRate))
            {
                discountRate = 0;
            }

            // 3. İndirim tutarını hesapla
            // (Ara Toplam * Yüzde / 100)
            decimal discountAmount = subTotal * (decimal)(discountRate / 100);

            // 4. Son Tutar
            decimal grandTotal = subTotal - discountAmount;
            if (_dailyRates != null)
            {
                // USD Hesapla
                if (_dailyRates.USD > 0)
                    txtTotalUSD.Text = (grandTotal / _dailyRates.USD).ToString("N2");
                else
                    txtTotalUSD.Text = "-";

                // EUR Hesapla
                if (_dailyRates.EUR > 0)
                    txtTotalEUR.Text = (grandTotal / _dailyRates.EUR).ToString("N2");
                else
                    txtTotalEUR.Text = "-";

                // GBP Hesapla
                if (_dailyRates.GBP > 0)
                    txtTotalGBP.Text = (grandTotal / _dailyRates.GBP).ToString("N2");
                else
                    txtTotalGBP.Text = "-";
            }

            // 5. Ekrana Yazdır
            if (txtSubTotal != null) txtSubTotal.Text = $"{subTotal:C2}";
            if (txtDiscountAmount != null) txtDiscountAmount.Text = $"-{discountAmount:C2}";
            if (txtGrandTotal != null) txtGrandTotal.Text = $"{grandTotal:C2}";
        }
        private void TxtDiscountRate_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateTotals();
        }

        // Kutuya sadece sayı girilmesini sağlar (Harf girilemez)
        private void TxtDiscountRate_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            // Regex ile sadece sayı kontrolü
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void PrintReceipt(Order order)
        {
            PrintDialog printDialog = new PrintDialog();

            // Kullanıcıya yazıcı seçtirmek istersek:
            if (printDialog.ShowDialog() == true)
            {
                // 1. Fiş Belgesini Oluştur (FlowDocument)
                FlowDocument doc = new FlowDocument();
                doc.PageWidth = 300; // Fiş kağıdı genelde dardır (80mm ~ 300px)
                doc.FontFamily = new System.Windows.Media.FontFamily("Consolas"); // Fiş yazı tipi
                doc.FontSize = 12;

                // 2. Başlık (Restoran Adı)
                Paragraph header = new Paragraph(new Run("Restaurant"));
                header.TextAlignment = TextAlignment.Center;
                header.FontSize = 16;
                header.FontWeight = FontWeights.Bold;
                doc.Blocks.Add(header);

                // 3. Bilgiler (Tarih, Masa)
                Paragraph info = new Paragraph();
                info.Inlines.Add(new Run($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}\n"));
                info.Inlines.Add(new Run($"Masa: {txtMasaBaslik.Text}\n"));
                info.Inlines.Add(new Run("--------------------------------\n"));
                doc.Blocks.Add(info);

                // 4. Ürünler
                Paragraph items = new Paragraph();
                foreach (var item in order.OrderDetails)
                {
                    // Örn: Adana Kebap (2 x 220,00) = 440,00
                    string line = $"{item.ProductName}\n";
                    string subLine = $"{item.Quantity} x {item.UnitPrice:N2} = {item.TotalPrice:N2} TL\n";

                    items.Inlines.Add(new Run(line) { FontWeight = FontWeights.Bold });
                    items.Inlines.Add(new Run(subLine));
                }
                items.Inlines.Add(new Run("--------------------------------\n"));
                doc.Blocks.Add(items);

                // 5. Toplamlar
                Paragraph totals = new Paragraph();
                totals.TextAlignment = TextAlignment.Right;

                // Ara Toplam
                totals.Inlines.Add(new Run($"Ara Toplam: {_basketItems.Sum(x => x.TotalPrice):C2}\n"));

                // İndirim Varsa
                if (order.DiscountRate > 0)
                {
                    totals.Inlines.Add(new Run($"İndirim (%{order.DiscountRate}): -{(order.TotalAmount - order.FinalAmount):C2}\n"));
                }

                // Genel Toplam (Büyük Yaz)
                totals.Inlines.Add(new Run($"TOPLAM: {order.FinalAmount:C2}") { FontSize = 16, FontWeight = FontWeights.Bold });

                doc.Blocks.Add(totals);

                // 6. Alt Bilgi
                Paragraph footer = new Paragraph(new Run("\nAfiyet Olsun!\nBizi Tercih Ettiğiniz İçin Teşekkürler."));
                footer.TextAlignment = TextAlignment.Center;
                footer.FontSize = 10;
                doc.Blocks.Add(footer);

                // 7. Yazdır
                // IDocumentPaginatorSource arayüzüne çevirip yazdırıyoruz
                printDialog.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Restoran Fişi");
            }
        }
    }

    // --- Helper Class for Basket ---
    public class BasketItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
        public bool IsAlreadySaved { get; set; } = false;
    }


}