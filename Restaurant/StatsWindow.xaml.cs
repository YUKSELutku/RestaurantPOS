using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.EntityFrameworkCore; // Include için gerekli
using Restaurant.Data;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Restaurant
{
    public partial class StatsWindow : Window
    {
        private readonly AppDbContext _context = new AppDbContext();

        public SeriesCollection SeriesCollection { get; set; }
        public string[] Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }

        public StatsWindow()
        {
            InitializeComponent();
            YFormatter = value => value.ToString("C0"); // Para birimi formatı

            // Açılışta Aylık grafiği getir
            LoadMonthlyGraph();
            DataContext = this;
        }

        // --- GÖRÜNÜRLÜK AYARI (Çubuk vs Pasta Geçişi) ---
        private void ShowBarChart()
        {
            chartSales.Visibility = Visibility.Visible;
            chartPie.Visibility = Visibility.Hidden;
        }

        private void ShowPieChart()
        {
            chartSales.Visibility = Visibility.Hidden;
            chartPie.Visibility = Visibility.Visible;
        }

        // ----------------------------------------------------
        // 1. GÜNLÜK CİRO
        // ----------------------------------------------------
        private void BtnDaily_Click(object sender, RoutedEventArgs e)
        {
            ShowBarChart();
            var startDate = DateTime.Today.AddDays(-30);

            var data = _context.Orders
                .Where(o => o.IsPaid == true && o.OrderDate >= startDate)
                .AsEnumerable()
                .GroupBy(o => o.OrderDate.Date)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Tarih = g.Key.ToString("dd MMM"),
                    Tutar = g.Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount)
                })
                .ToList();

            UpdateBarGraph(data.Select(x => x.Tarih).ToArray(), data.Select(x => x.Tutar).ToArray(), "Günlük Ciro");
        }

        // ----------------------------------------------------
        // 2. AYLIK CİRO
        // ----------------------------------------------------
        private void BtnMonthly_Click(object sender, RoutedEventArgs e)
        {
            LoadMonthlyGraph();
        }

        private void LoadMonthlyGraph()
        {
            ShowBarChart();
            var startDate = DateTime.Today.AddMonths(-12);

            var data = _context.Orders
                .Where(o => o.IsPaid == true && o.OrderDate >= startDate)
                .AsEnumerable()
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    Tarih = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Tutar = g.Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount)
                })
                .ToList();

            UpdateBarGraph(data.Select(x => x.Tarih).ToArray(), data.Select(x => x.Tutar).ToArray(), "Aylık Ciro");
        }

        // ----------------------------------------------------
        // 3. YILLIK CİRO
        // ----------------------------------------------------
        private void BtnYearly_Click(object sender, RoutedEventArgs e)
        {
            ShowBarChart();
            var data = _context.Orders
                .Where(o => o.IsPaid == true)
                .AsEnumerable()
                .GroupBy(o => o.OrderDate.Year)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Tarih = g.Key.ToString(),
                    Tutar = g.Sum(o => o.FinalAmount == 0 ? o.TotalAmount : o.FinalAmount)
                })
                .ToList();

            UpdateBarGraph(data.Select(x => x.Tarih).ToArray(), data.Select(x => x.Tutar).ToArray(), "Yıllık Ciro");
        }

        // --- ÇUBUK GRAFİK GÜNCELLEME YARDIMCISI ---
        private void UpdateBarGraph(string[] labels, decimal[] values, string title)
        {
            Labels = labels;
            SeriesCollection = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = title,
                    Values = new ChartValues<decimal>(values),
                    DataLabels = true,
                    FontSize = 14
                }
            };
            DataContext = null;
            DataContext = this;
        }

        // ----------------------------------------------------
        // 4. KATEGORİ ANALİZİ (PASTA GRAFİĞİ) 🍰
        // ----------------------------------------------------
        private void BtnCategory_Click(object sender, RoutedEventArgs e)
        {
            ShowPieChart(); // Pasta grafiğini aç, diğerini gizle

            // 1. Veriyi Çek: OrderDetails tablosundan Kategori isimlerine ulaş
            var categoryData = _context.OrderDetails
                .Include(od => od.Product)
                .ThenInclude(p => p.Category)
                .Include(od => od.Order)
                .Where(od => od.Order.IsPaid == true)
                .AsEnumerable()
                .GroupBy(od => od.Product.Category.Name)
                .Select(g => new
                {
                    KategoriAdi = g.Key,
                    ToplamSatis = g.Sum(od => od.TotalPrice)
                })
                .OrderByDescending(x => x.ToplamSatis)
                .ToList();

            // 2. Pasta Dilimlerini Oluştur
            Func<ChartPoint, string> labelPoint = chartPoint =>
                string.Format("{0} ({1:P})", chartPoint.Y.ToString("C0"), chartPoint.Participation);

            SeriesCollection pieSeries = new SeriesCollection();

            foreach (var item in categoryData)
            {
                pieSeries.Add(new PieSeries
                {
                    Title = item.KategoriAdi,
                    Values = new ChartValues<decimal> { item.ToplamSatis },
                    DataLabels = true,
                    LabelPoint = labelPoint
                });
            }

            // 3. Grafiğe Bağla
            chartPie.Series = pieSeries;
        }
    }
}