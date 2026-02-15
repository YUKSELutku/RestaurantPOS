using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Models
{
    class Category
    {
        public int Id { get; set; } // Birincil Anahtar (PK)
        public string Name { get; set; } // Kategori Adı

        // Bir kategoride birden fazla ürün olabilir (İlişki)
        public List<Product> Products { get; set; }
    }
}
