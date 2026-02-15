using Restaurant.Data;
using Restaurant.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Restaurant
{
    public partial class TableLayoutWindow : Window
    {
        AppDbContext _context = new AppDbContext();

        // Sürükleme için gerekli değişkenler
        bool _isDragging = false;
        Point _clickPosition;
        Button _selectedButton;

        public TableLayoutWindow()
        {
            InitializeComponent();
            LoadTablesToCanvas();
        }

        private void LoadTablesToCanvas()
        {
            var tables = _context.Tables.ToList();

            foreach (var table in tables)
            {
                Button btn = new Button();
                btn.Content = table.TableName;
                btn.Width = 100;
                btn.Height = 100;
                btn.Background = Brushes.LightBlue;
                btn.FontWeight = FontWeights.Bold;

                // Masanın ID'sini butona sakla (Kaydederken lazım olacak)
                btn.Tag = table.Id;

                // Veritabanındaki konuma yerleştir
                Canvas.SetLeft(btn, table.X);
                Canvas.SetTop(btn, table.Y);

                // --- SÜRÜKLEME OLAYLARI ---
                btn.PreviewMouseLeftButtonDown += Btn_MouseDown;
                btn.PreviewMouseMove += Btn_MouseMove;
                btn.PreviewMouseLeftButtonUp += Btn_MouseUp;

                canvasRestaurant.Children.Add(btn);
            }
        }

        // 1. Mouse Tıklandığında: Sürüklemeyi Başlat
        private void Btn_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _selectedButton = sender as Button;

            // Tıkladığımız noktanın butonun sol üst köşesine göre konumu
            _clickPosition = e.GetPosition(_selectedButton);

            // Mouse'u butona kilitle (Hızlı hareket ettirince kaçmasın diye)
            _selectedButton.CaptureMouse();
        }

        // 2. Mouse Hareket Ettikçe: Butonu Taşı
        private void Btn_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && _selectedButton != null)
            {
                // Mouse'un Canvas üzerindeki anlık konumu
                Point currentPos = e.GetPosition(canvasRestaurant);

                // Yeni koordinatı hesapla (Mouse konumu - Tıklanan nokta)
                double newLeft = currentPos.X - _clickPosition.X;
                double newTop = currentPos.Y - _clickPosition.Y;

                // Canvas dışına çıkmasını engelle (Opsiyonel)
                if (newLeft < 0) newLeft = 0;
                if (newTop < 0) newTop = 0;

                // Butonu yeni yere koy
                Canvas.SetLeft(_selectedButton, newLeft);
                Canvas.SetTop(_selectedButton, newTop);
            }
        }

        // 3. Mouse Bırakıldığında: Sürüklemeyi Bitir
        private void Btn_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            if (_selectedButton != null)
            {
                _selectedButton.ReleaseMouseCapture();
                _selectedButton = null;
            }
        }

        // --- KONUMLARI KAYDET ---
        private void BtnSavePositions_Click(object sender, RoutedEventArgs e)
        {
            // Canvas içindeki tüm butonları gez
            foreach (var child in canvasRestaurant.Children)
            {
                if (child is Button btn)
                {
                    int tableId = (int)btn.Tag;

                    // Bu masayı veritabanında bul
                    var table = _context.Tables.Find(tableId);
                    if (table != null)
                    {
                        // Yeni koordinatları güncelle
                        table.X = Canvas.GetLeft(btn);
                        table.Y = Canvas.GetTop(btn);
                    }
                }
            }

            _context.SaveChanges();
            MessageBox.Show("Masa düzeni başarıyla kaydedildi. Uygulamayı kapatıp açın!", "Bilgi");
        }
    }
}