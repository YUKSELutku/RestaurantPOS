using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Restaurant.Models;

namespace Restaurant.Data
{
    class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<AppSetting> AppSettings { get; set; }


        // Veritabanı ayarları
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            // 1. Belgelerim klasörünün yolunu bul
            string folderPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);

            // 2. Proje için bir alt klasör yolu belirle (Örn: Belgelerim\Restaurant)
            string appFolder = System.IO.Path.Combine(folderPath, "Restaurant");

            // 3. Klasör yoksa oluştur (Burası önemli!)
            if (!System.IO.Directory.Exists(appFolder))
            {
                System.IO.Directory.CreateDirectory(appFolder);
            }

            // 4. Veritabanı dosyasının tam yolu
            string dbPath = System.IO.Path.Combine(appFolder, "Restoran.db");

            // 5. Bağlan
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>()
        .HasOne(o => o.Table)
        .WithMany()
        .HasForeignKey(o => o.TableId)
        .OnDelete(DeleteBehavior.SetNull);
            /*
            // ============================================================
            // 1. KATEGORİLER (10 ADET)
            // ============================================================
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Çorbalar" },
                new Category { Id = 2, Name = "Başlangıçlar" },
                new Category { Id = 3, Name = "Kırmızı Etler" },
                new Category { Id = 4, Name = "Tavuk Yemekleri" },
                new Category { Id = 5, Name = "Deniz Ürünleri" },
                new Category { Id = 6, Name = "Fast Food" },
                new Category { Id = 7, Name = "Makarnalar" },
                new Category { Id = 8, Name = "Pide & Pizza" },
                new Category { Id = 9, Name = "Tatlılar" },
                new Category { Id = 10, Name = "İçecekler" }
            );

            // ============================================================
            // 2. ÜRÜNLER (TOPLAM 100 ADET - Her Kategoriye 10 Tane)
            // ============================================================
            modelBuilder.Entity<Product>().HasData(
                // --- 1. ÇORBALAR (ID: 1-10) ---
                new Product { Id = 1, CategoryId = 1, Name = "Mercimek Çorbası", Price = 60 },
                new Product { Id = 2, CategoryId = 1, Name = "Ezogelin Çorbası", Price = 60 },
                new Product { Id = 3, CategoryId = 1, Name = "Yayla Çorbası", Price = 60 },
                new Product { Id = 4, CategoryId = 1, Name = "Domates Çorbası", Price = 65 },
                new Product { Id = 5, CategoryId = 1, Name = "Tavuk Suyu Çorba", Price = 70 },
                new Product { Id = 6, CategoryId = 1, Name = "Kelle Paça", Price = 140 },
                new Product { Id = 7, CategoryId = 1, Name = "İşkembe Çorbası", Price = 130 },
                new Product { Id = 8, CategoryId = 1, Name = "Tarhana Çorbası", Price = 60 },
                new Product { Id = 9, CategoryId = 1, Name = "Mantar Çorbası", Price = 70 },
                new Product { Id = 10, CategoryId = 1, Name = "Brokoli Çorbası", Price = 65 },

                // --- 2. BAŞLANGIÇLAR (ID: 11-20) ---
                new Product { Id = 11, CategoryId = 2, Name = "Parmak Patates", Price = 70 },
                new Product { Id = 12, CategoryId = 2, Name = "Elma Dilim Patates", Price = 80 },
                new Product { Id = 13, CategoryId = 2, Name = "Sigara Böreği", Price = 90 },
                new Product { Id = 14, CategoryId = 2, Name = "Paçanga Böreği", Price = 110 },
                new Product { Id = 15, CategoryId = 2, Name = "Soğan Halkası", Price = 70 },
                new Product { Id = 16, CategoryId = 2, Name = "Mozzarella Stick", Price = 100 },
                new Product { Id = 17, CategoryId = 2, Name = "Kalamar Tava", Price = 200 },
                new Product { Id = 18, CategoryId = 2, Name = "Karides Güveç", Price = 250 },
                new Product { Id = 19, CategoryId = 2, Name = "Humus", Price = 60 },
                new Product { Id = 20, CategoryId = 2, Name = "Haydari", Price = 60 },

                // --- 3. KIRMIZI ETLER (ID: 21-30) ---
                new Product { Id = 21, CategoryId = 3, Name = "Adana Kebap", Price = 240 },
                new Product { Id = 22, CategoryId = 3, Name = "Urfa Kebap", Price = 240 },
                new Product { Id = 23, CategoryId = 3, Name = "İskender Kebap", Price = 300 },
                new Product { Id = 24, CategoryId = 3, Name = "Beyti Sarma", Price = 280 },
                new Product { Id = 25, CategoryId = 3, Name = "Kuzu Şiş", Price = 290 },
                new Product { Id = 26, CategoryId = 3, Name = "Dana Antrikot", Price = 450 },
                new Product { Id = 27, CategoryId = 3, Name = "Izgara Köfte", Price = 220 },
                new Product { Id = 28, CategoryId = 3, Name = "Saç Kavurma", Price = 260 },
                new Product { Id = 29, CategoryId = 3, Name = "Hünkar Beğendi", Price = 280 },
                new Product { Id = 30, CategoryId = 3, Name = "Ali Nazik", Price = 270 },

                // --- 4. TAVUK YEMEKLERİ (ID: 31-40) ---
                new Product { Id = 31, CategoryId = 4, Name = "Tavuk Şiş", Price = 180 },
                new Product { Id = 32, CategoryId = 4, Name = "Tavuk Kanat", Price = 180 },
                new Product { Id = 33, CategoryId = 4, Name = "Köri Soslu Tavuk", Price = 190 },
                new Product { Id = 34, CategoryId = 4, Name = "Tavuk Sote", Price = 180 },
                new Product { Id = 35, CategoryId = 4, Name = "Tavuk Şnitzel", Price = 170 },
                new Product { Id = 36, CategoryId = 4, Name = "Izgara Tavuk Göğüs", Price = 170 },
                new Product { Id = 37, CategoryId = 4, Name = "Kekikli Tavuk", Price = 175 },
                new Product { Id = 38, CategoryId = 4, Name = "Çıtır Tavuk Kovası", Price = 220 },
                new Product { Id = 39, CategoryId = 4, Name = "Tavuk Külbastı", Price = 200 },
                new Product { Id = 40, CategoryId = 4, Name = "Mantar Soslu Tavuk", Price = 195 },

                // --- 5. DENİZ ÜRÜNLERİ (ID: 41-50) ---
                new Product { Id = 41, CategoryId = 5, Name = "Levrek Izgara", Price = 280 },
                new Product { Id = 42, CategoryId = 5, Name = "Çupra Izgara", Price = 280 },
                new Product { Id = 43, CategoryId = 5, Name = "Somon Izgara", Price = 320 },
                new Product { Id = 44, CategoryId = 5, Name = "Hamsi Tava", Price = 180 },
                new Product { Id = 45, CategoryId = 5, Name = "Karides Tava", Price = 250 },
                new Product { Id = 46, CategoryId = 5, Name = "Midye Dolma (10'lu)", Price = 100 },
                new Product { Id = 47, CategoryId = 5, Name = "Kalamar Izgara", Price = 240 },
                new Product { Id = 48, CategoryId = 5, Name = "Balık Ekmek", Price = 120 },
                new Product { Id = 49, CategoryId = 5, Name = "Kiremitte Alabalık", Price = 200 },
                new Product { Id = 50, CategoryId = 5, Name = "Mezgit Tava", Price = 190 },

                // --- 6. FAST FOOD & BURGER (ID: 51-60) ---
                new Product { Id = 51, CategoryId = 6, Name = "Klasik Hamburger", Price = 200 },
                new Product { Id = 52, CategoryId = 6, Name = "Cheeseburger", Price = 220 },
                new Product { Id = 53, CategoryId = 6, Name = "Tavuk Burger", Price = 180 },
                new Product { Id = 54, CategoryId = 6, Name = "Steak Burger", Price = 260 },
                new Product { Id = 55, CategoryId = 6, Name = "Hot Dog", Price = 150 },
                new Product { Id = 56, CategoryId = 6, Name = "Kumru", Price = 160 },
                new Product { Id = 57, CategoryId = 6, Name = "Ayvalık Tostu", Price = 140 },
                new Product { Id = 58, CategoryId = 6, Name = "Kaşarlı Tost", Price = 100 },
                new Product { Id = 59, CategoryId = 6, Name = "Karışık Tost", Price = 120 },
                new Product { Id = 60, CategoryId = 6, Name = "Döner Dürüm", Price = 150 },

                // --- 7. MAKARNALAR (ID: 61-70) ---
                new Product { Id = 61, CategoryId = 7, Name = "Spagetti Bolonez", Price = 180 },
                new Product { Id = 62, CategoryId = 7, Name = "Spagetti Napoliten", Price = 160 },
                new Product { Id = 63, CategoryId = 7, Name = "Fettuccine Alfredo", Price = 190 },
                new Product { Id = 64, CategoryId = 7, Name = "Penne Arabiata", Price = 170 },
                new Product { Id = 65, CategoryId = 7, Name = "Ev Mantısı", Price = 200 },
                new Product { Id = 66, CategoryId = 7, Name = "Lazanya", Price = 220 },
                new Product { Id = 67, CategoryId = 7, Name = "Pesto Soslu Makarna", Price = 190 },
                new Product { Id = 68, CategoryId = 7, Name = "Cevizli Erişte", Price = 150 },
                new Product { Id = 69, CategoryId = 7, Name = "Fırın Makarna", Price = 160 },
                new Product { Id = 70, CategoryId = 7, Name = "Peynirli Tortellini", Price = 210 },

                // --- 8. PİDE & PİZZA (ID: 71-80) ---
                new Product { Id = 71, CategoryId = 8, Name = "Lahmacun", Price = 70 },
                new Product { Id = 72, CategoryId = 8, Name = "Kıymalı Pide", Price = 180 },
                new Product { Id = 73, CategoryId = 8, Name = "Kaşarlı Pide", Price = 160 },
                new Product { Id = 74, CategoryId = 8, Name = "Kuşbaşılı Pide", Price = 200 },
                new Product { Id = 75, CategoryId = 8, Name = "Sucuklu Pide", Price = 190 },
                new Product { Id = 76, CategoryId = 8, Name = "Karışık Pide", Price = 220 },
                new Product { Id = 77, CategoryId = 8, Name = "Margarita Pizza", Price = 180 },
                new Product { Id = 78, CategoryId = 8, Name = "Karışık Pizza", Price = 220 },
                new Product { Id = 79, CategoryId = 8, Name = "Pepperoni Pizza", Price = 230 },
                new Product { Id = 80, CategoryId = 8, Name = "Vejetaryen Pizza", Price = 200 },

                // --- 9. TATLILAR (ID: 81-90) ---
                new Product { Id = 81, CategoryId = 9, Name = "Künefe", Price = 160 },
                new Product { Id = 82, CategoryId = 9, Name = "Fıstıklı Baklava", Price = 200 },
                new Product { Id = 83, CategoryId = 9, Name = "Fırın Sütlaç", Price = 90 },
                new Product { Id = 84, CategoryId = 9, Name = "Kazandibi", Price = 90 },
                new Product { Id = 85, CategoryId = 9, Name = "Tiramisu", Price = 100 },
                new Product { Id = 86, CategoryId = 9, Name = "Cheesecake", Price = 110 },
                new Product { Id = 87, CategoryId = 9, Name = "Profiterol", Price = 100 },
                new Product { Id = 88, CategoryId = 9, Name = "Sufle", Price = 120 },
                new Product { Id = 89, CategoryId = 9, Name = "Maraş Dondurması", Price = 60 },
                new Product { Id = 90, CategoryId = 9, Name = "Katmer", Price = 200 },

                // --- 10. İÇECEKLER (ID: 91-100) ---
                new Product { Id = 91, CategoryId = 10, Name = "Demleme Çay", Price = 20 },
                new Product { Id = 92, CategoryId = 10, Name = "Türk Kahvesi", Price = 50 },
                new Product { Id = 93, CategoryId = 10, Name = "Su (Küçük)", Price = 15 },
                new Product { Id = 94, CategoryId = 10, Name = "Ayran", Price = 35 },
                new Product { Id = 95, CategoryId = 10, Name = "Kola", Price = 45 },
                new Product { Id = 96, CategoryId = 10, Name = "Fanta", Price = 45 },
                new Product { Id = 97, CategoryId = 10, Name = "Gazoz", Price = 45 },
                new Product { Id = 98, CategoryId = 10, Name = "Şalgam Suyu", Price = 35 },
                new Product { Id = 99, CategoryId = 10, Name = "Limonata", Price = 60 },
                new Product { Id = 100, CategoryId = 10, Name = "Portakal Suyu", Price = 70 }
            );*/

            // 3. Masaları Ekle (10 tane masa oluşturalım)
            modelBuilder.Entity<Table>().HasData(
                new Table { Id = 1, TableName = "Masa 1", IsOccupied = false }           
            );
            // 4. Uygulama Ayarları - Örnek: Stok Takibi Açık mı Kapalı mı?
            modelBuilder.Entity<AppSetting>().HasData(
            new AppSetting { Id = 1, Key = "IsStockTrackingEnabled", Value = "False" }
            );
        }

    }
}
