using Restaurant.Data; // Ensure this matches your namespace
using Restaurant.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Restaurant
{
    public partial class TableWindow : Window
    {
        private readonly AppDbContext _context = new AppDbContext();

        public TableWindow()
        {
            InitializeComponent();
            LoadTables();
        }

        private void LoadTables() // İsim İngilizce oldu dikkat
        {
            canvasTables.Children.Clear(); // wpTables yerine canvasTables

            var tables = _context.Tables.ToList();

            foreach (var table in tables)
            {
                Button btn = new Button();
                btn.Content = table.TableName;
                btn.Width = 100;  // İsteğe göre küçültüp büyütebilirsiniz
                btn.Height = 100;
                btn.FontSize = 16;
                btn.FontWeight = FontWeights.Bold;
                btn.Tag = table; // Masanın kendisini sakla

                // Renk ayarı
                if (table.IsOccupied)
                {
                    btn.Background = Brushes.Red;
                    btn.Foreground = Brushes.White;
                }
                else
                {
                    btn.Background = Brushes.LightGreen;
                    btn.Foreground = Brushes.Black;
                }

                // --- KONUMLANDIRMA ---
                Canvas.SetLeft(btn, table.X);
                Canvas.SetTop(btn, table.Y);

                btn.Click += Table_Click;
                canvasTables.Children.Add(btn);
            }
        }

        private void Table_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Table selectedTable = btn.Tag as Table;

            // Eğer masa DOLU ise (Kırmızıysa)
            if (selectedTable.IsOccupied)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"{selectedTable.TableName} şu an dolu.\n\n" +
                    "EVET -> Sipariş Eklemeye Devam Et\n" +
                    "HAYIR -> İşlem Yapma (İptal)",
                    "Masa Dolu",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Sipariş eklemeye git
                    MainWindow orderScreen = new MainWindow(selectedTable.Id, selectedTable.TableName);
                    orderScreen.Show();
                    this.Close();
                }
                // Hayır derse hiçbir şey yapma, ekranda kal.
            }
            else
            {
                // Masa BOŞ ise (Yeşilse) direkt aç
                MainWindow orderScreen = new MainWindow(selectedTable.Id, selectedTable.TableName);
                orderScreen.Show();
                this.Close();
            }
        }
        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            HistoryWindow history = new HistoryWindow();
            history.Show();
        }
        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow admin = new AdminWindow();
            admin.Show();
        }
        private void BtnKitchen_Click(object sender, RoutedEventArgs e)
        {
            KitchenWindow kitchen = new KitchenWindow();
            kitchen.Show();
        }
        private void BtnAllRecords_Click(object sender, RoutedEventArgs e)
        {
            AllRecordsWindow archive = new AllRecordsWindow();
            archive.Show();
        }
        private void BtnStats_Click(object sender, RoutedEventArgs e)
        {
            StatsWindow stats = new StatsWindow();
            stats.Show();
        }
    }
}