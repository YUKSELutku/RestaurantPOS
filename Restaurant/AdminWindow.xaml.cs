using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.Models;

using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Restaurant
{
    public partial class AdminWindow : Window
    {
        AppDbContext _context = new AppDbContext();

        // Seçilen ID'ler
        private int _selectedProductId = 0;
        private int _selectedCategoryId = 0;
        private int _selectedTableId = 0;

        public AdminWindow()
        {
            InitializeComponent();
            LoadAllData();
        }

        // --- TÜM VERİLERİ YÜKLE ---
        private void LoadAllData()
        {
            // 1. Ürünleri Yükle
            gridProducts.ItemsSource = _context.Products.Include(p => p.Category).ToList();

            // 2. Kategorileri Yükle (Hem listeye hem ComboBox'a)
            var categories = _context.Categories.ToList();

            gridCategories.ItemsSource = categories; // Kategori Sekmesindeki Liste

            cmbCategories.ItemsSource = categories;  // Ürün Sekmesindeki Açılır Menü
            cmbCategories.DisplayMemberPath = "Name";
            cmbCategories.SelectedValuePath = "Id";
            LoadTables();

            var setting = _context.AppSettings.FirstOrDefault(x => x.Key == "IsStockTrackingEnabled");
            if (setting != null)
            {
                // Olayı tetiklemeden değeri ata (Event handler'ı geçici çıkarıp takıyoruz)
                chkStockTracking.Checked -= ChkStockTracking_Changed;
                chkStockTracking.Unchecked -= ChkStockTracking_Changed;

                chkStockTracking.IsChecked = bool.Parse(setting.Value);

                chkStockTracking.Checked += ChkStockTracking_Changed;
                chkStockTracking.Unchecked += ChkStockTracking_Changed;
            }

        }

        // ==========================================
        //       SEKME 1: ÜRÜN İŞLEMLERİ
        // ==========================================
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text) || cmbCategories.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ürün bilgilerini eksiksiz girin.", "Uyarı");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price)) { MessageBox.Show("Geçersiz fiyat."); return; }

            if (_selectedProductId == 0)
            {
                // Yeni Ürün
                Product newProduct = new Product
                {
                    Name = txtName.Text,
                    Price = price,
                    CategoryId = (int)cmbCategories.SelectedValue,
                    StockQuantity = int.Parse(txtStock.Text)
                };
                _context.Products.Add(newProduct);
            }
            else
            {
                // Güncelleme
                var product = _context.Products.Find(_selectedProductId);
                if (product != null)
                {
                    product.Name = txtName.Text;
                    product.Price = price;
                    product.CategoryId = (int)cmbCategories.SelectedValue;
                    product.StockQuantity = int.Parse(txtStock.Text);
                }
            }

            _context.SaveChanges();
            ClearProductForm();
            LoadAllData();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProductId == 0) return;

            if (MessageBox.Show("Bu ürünü silmek istiyor musunuz?", "Onay", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var product = _context.Products.Find(_selectedProductId);
                if (product != null)
                {
                    _context.Products.Remove(product);
                    _context.SaveChanges();
                    ClearProductForm();
                    LoadAllData();
                }
            }
        }

        private void GridProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = gridProducts.SelectedItem as Product;
            if (selected != null)
            {
                _selectedProductId = selected.Id;
                txtName.Text = selected.Name;
                txtPrice.Text = selected.Price.ToString();
                cmbCategories.SelectedValue = selected.CategoryId;
                btnSave.Content = "GÜNCELLE";
                btnDelete.IsEnabled = true;
                txtStock.Text = selected.StockQuantity.ToString();
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e) => ClearProductForm();

        private void ClearProductForm()
        {
            _selectedProductId = 0;
            txtName.Clear();
            txtPrice.Clear();
            cmbCategories.SelectedIndex = -1;
            btnSave.Content = "KAYDET";
            btnDelete.IsEnabled = false;
        }

        // ==========================================
        //       SEKME 2: KATEGORİ İŞLEMLERİ
        // ==========================================
        private void BtnSaveCat_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCatName.Text))
            {
                MessageBox.Show("Kategori adı boş olamaz.", "Uyarı");
                return;
            }

            if (_selectedCategoryId == 0)
            {
                // Yeni Kategori
                Category newCat = new Category { Name = txtCatName.Text };
                _context.Categories.Add(newCat);
            }
            else
            {
                // Güncelleme
                var cat = _context.Categories.Find(_selectedCategoryId);
                if (cat != null) cat.Name = txtCatName.Text;
            }

            _context.SaveChanges();
            ClearCategoryForm();
            LoadAllData(); // Hem listeyi hem de Ürün sekmesindeki ComboBox'ı günceller
            MessageBox.Show("Kategori kaydedildi.");
        }


        private void BtnDeleteCat_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCategoryId == 0) return;

            // GÜVENLİK KONTROLÜ: Bu kategoriye ait ürün var mı?
            bool hasProducts = _context.Products.Any(p => p.CategoryId == _selectedCategoryId);
            if (hasProducts)
            {
                MessageBox.Show("Bu kategoriye ait ürünler var! Önce ürünleri silin veya başka kategoriye taşıyın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Kategoriyi silmek istiyor musunuz?", "Onay", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var cat = _context.Categories.Find(_selectedCategoryId);
                if (cat != null)
                {
                    _context.Categories.Remove(cat);
                    _context.SaveChanges();
                    ClearCategoryForm();
                    LoadAllData();
                }
            }
        }

        private void GridCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = gridCategories.SelectedItem as Category;
            if (selected != null)
            {
                _selectedCategoryId = selected.Id;
                txtCatName.Text = selected.Name;
                btnSaveCat.Content = "GÜNCELLE";
                btnDeleteCat.IsEnabled = true;
            }
        }

        private void BtnClearCat_Click(object sender, RoutedEventArgs e) => ClearCategoryForm();

        private void ClearCategoryForm()
        {
            _selectedCategoryId = 0;
            txtCatName.Clear();
            btnSaveCat.Content = "KAYDET";
            btnDeleteCat.IsEnabled = false;
        }
        // ==========================================
        //       SEKME 3: MASA İŞLEMLERİ
        // ==========================================

        // Masaları Yükle (LoadAllData metodunun içine de bunu eklemeyi unutma!)
        private void LoadTables()
        {
            gridTables.ItemsSource = _context.Tables.ToList();
        }

        private void BtnSaveTable_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTableName.Text))
            {
                MessageBox.Show("Masa adı boş olamaz.", "Uyarı");
                return;
            }

            if (_selectedTableId == 0)
            {
                // Yeni Masa Ekle
                Table newTable = new Table
                {
                    TableName = txtTableName.Text,
                    IsOccupied = false
                };
                _context.Tables.Add(newTable);
            }
            else
            {
                // Güncelle
                var table = _context.Tables.Find(_selectedTableId);
                if (table != null) table.TableName = txtTableName.Text;
            }

            _context.SaveChanges();
            ClearTableForm();
            LoadTables(); // Listeyi yenile
            MessageBox.Show("Masa kaydedildi.");
        }

        private void BtnDeleteTable_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTableId == 0) return;

            var table = _context.Tables.Find(_selectedTableId);
            if (table == null) return;

            // GÜVENLİK: Masa şu an doluysa silme! (Müşteri otururken masa altından çekilmez :) )
            if (table.IsOccupied)
            {
                MessageBox.Show("Bu masa şu an DOLU! Silmeden önce hesabı kapatın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Masayı silmek istiyor musunuz?\n(Geçmiş siparişlerde masa bilgisi 'Bilinmiyor' olarak görünecektir.)", "Onay", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Tables.Remove(table);
                _context.SaveChanges();
                ClearTableForm();
                LoadTables();
            }
        }

        private void GridTables_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = gridTables.SelectedItem as Table;
            if (selected != null)
            {
                _selectedTableId = selected.Id;
                txtTableName.Text = selected.TableName;
                btnSaveTable.Content = "GÜNCELLE";
                btnDeleteTable.IsEnabled = true;
            }
        }

        private void BtnClearTable_Click(object sender, RoutedEventArgs e) => ClearTableForm();

        private void ClearTableForm()
        {
            _selectedTableId = 0;
            txtTableName.Clear();
            btnSaveTable.Content = "KAYDET";
            btnDeleteTable.IsEnabled = false;
        }
        private void BtnOpenLayout_Click(object sender, RoutedEventArgs e)
        {
            TableLayoutWindow layoutWin = new TableLayoutWindow();
            layoutWin.ShowDialog(); // ShowDialog: Bu pencere kapanmadan arkadakine dokunulmaz
        }
        private void ChkStockTracking_Changed(object sender, RoutedEventArgs e)
        {
            var setting = _context.AppSettings.FirstOrDefault(x => x.Key == "IsStockTrackingEnabled");
            if (setting != null)
            {
                setting.Value = chkStockTracking.IsChecked.ToString();
                _context.SaveChanges();
            }
        }
        // --- DEMO VERİ OLUŞTURUCU ---
        private void BtnGenerateData_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Veritabanına geçmişe dönük 5000 adet rastgele sipariş eklenecek.\nBu işlem grafiklerinizi doldurmak içindir.\n\nOnaylıyor musunuz?",
                "Demo Veri Üretimi",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.No) return;

            // Gerekli listeleri hafızaya al (Hız için)
            var products = _context.Products.ToList();
            var tables = _context.Tables.ToList();

            if (products.Count == 0 || tables.Count == 0)
            {
                MessageBox.Show("Önce menüye ürün ve masa eklemelisiniz!", "Hata");
                return;
            }

            Random rnd = new Random();
            string[] paymentMethods = { "Nakit", "Kredi Kartı", "Multinet", "Pluxee", "Setcard","Ticket Restaurant","Metropol","Diğer" };

            // 5000 Adet Sipariş Oluştur
            for (int i = 0; i < 5000; i++)
            {
                // 1. Rastgele Tarih (Son 180 gün içinde)
                // Sabah 10:00 ile Gece 23:00 arası rastgele saat
                int daysBack = rnd.Next(0, 1800);
                int hour = rnd.Next(10, 23);
                int minute = rnd.Next(0, 59);
                DateTime orderDate = DateTime.Today.AddDays(-daysBack).AddHours(hour).AddMinutes(minute);

                // 2. Rastgele Masa
                var randomTable = tables[rnd.Next(tables.Count)];

                // 3. Sipariş Başlığı
                Order newOrder = new Order
                {
                    TableId = randomTable.Id, // Masa ID
                    OrderDate = orderDate,
                    IsPaid = true,            // Ödenmiş
                    IsDayClosed = true,       // Günü kapatılmış (Arşivlik)
                    PaymentMethod = paymentMethods[rnd.Next(paymentMethods.Length)], // Rastgele ödeme tipi
                    OrderDetails = new System.Collections.Generic.List<OrderDetail>()
                };

                // 4. Rastgele Ürünler Ekle (Her siparişte 1 ile 5 çeşit ürün olsun)
                int itemCount = rnd.Next(1, 6);
                decimal totalAmount = 0;

                for (int j = 0; j < itemCount; j++)
                {
                    var randomProduct = products[rnd.Next(products.Count)];
                    int quantity = rnd.Next(1, 6); // 1 veya 2 adet

                    newOrder.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = randomProduct.Id,
                        ProductName = randomProduct.Name,
                        Quantity = quantity,
                        UnitPrice = randomProduct.Price,
                        TotalPrice = randomProduct.Price * quantity
                    });

                    totalAmount += randomProduct.Price * quantity;
                }

                // 5. Tutarları Ata
                newOrder.TotalAmount = totalAmount;
                newOrder.DiscountRate = 0;
                newOrder.FinalAmount = totalAmount; // İndirim yok varsayalım

                _context.Orders.Add(newOrder);
            }

            _context.SaveChanges();
            MessageBox.Show("Başarıyla 5000 adet geçmiş sipariş eklendi!\nŞimdi 'Grafik Analiz' veya 'Tüm Arşiv' sayfasına bakabilirsiniz.", "İşlem Tamam");
        }

    }
}