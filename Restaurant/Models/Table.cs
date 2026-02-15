using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Models
{
    class Table
    {
        public int Id { get; set; }
        public string TableName { get; set; } // Örn: "Masa 5" veya "Bahçe 2"
        public bool IsOccupied { get; set; } // Dolu mu boş mu?
        public double X { get; set; } = 0; // Soldan boşluk (Canvas.Left)
        public double Y { get; set; } = 0; // Yukarıdan boşluk (Canvas.Top)
    }
}
