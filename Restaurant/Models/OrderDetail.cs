using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Models
{
    class OrderDetail
    {
        
        public int Id { get; set; }
        public int OrderId { get; set; } // Hangi siparişe ait?
        public Order Order { get; set; }

        public int ProductId { get; set; } // Hangi ürün?
        public Product Product { get; set; }

        public string ProductName { get; set; } // Ürün adı değişirse diye ismini de saklayalım
        public int Quantity { get; set; }       // Kaç tane?
        public decimal UnitPrice { get; set; }  // O anki satış fiyatı
        public decimal TotalPrice { get; set; } // Satır toplamı (Adet * Fiyat)
    
    }
}

