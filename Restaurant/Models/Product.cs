using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Models
{
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; } // Para birimi için her zaman decimal kullanılır
        // Hangi kategoriye ait? (İlişki - Foreign Key)
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int StockQuantity { get; set; } = 0; // Stok takibi için
    }
}
