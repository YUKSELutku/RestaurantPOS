using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading; // Timer için gerekli

namespace Restaurant
{
    public partial class KitchenWindow : Window
    {
        AppDbContext _context = new AppDbContext();
        DispatcherTimer _timer;

        public KitchenWindow()
        {
            InitializeComponent();
            LoadOrders();
            StartAutoRefresh();
        }

        // --- Her 5 Saniyede Bir Yenile ---
        private void StartAutoRefresh()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += (s, e) => LoadOrders(); // Her tıkta LoadOrders çalışsın
            _timer.Start();
        }

        private void LoadOrders()
        {
            // Sadece "Pending" olan ve Ödenmemiş siparişleri getir
            var orders = _context.Orders
                                 .Include(o => o.Table)
                                 .Include(o => o.OrderDetails)
                                 .Where(o => o.OrderStatus == "Pending" && o.IsPaid == false)
                                 .OrderBy(o => o.OrderDate) // Eskiden yeniye sırala
                                 .ToList();

            icOrders.ItemsSource = orders;
        }

        // --- AŞÇI "HAZIR" DEDİĞİNDE ---
        private void BtnReady_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int orderId = (int)btn.Tag;

            var order = _context.Orders.Find(orderId);
            if (order != null)
            {
                order.OrderStatus = "Ready"; // Durumu değiştir
                _context.SaveChanges();
                LoadOrders(); // Listeyi hemen güncelle
            }
        }
    }
}