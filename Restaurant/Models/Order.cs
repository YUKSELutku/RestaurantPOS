using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Models
{
    class Order
    {
        public int Id { get; set; }
        public int? TableId { get; set; }        // Hangi masa?                                          
        public virtual Table Table { get; set; } // (Sipariş ile Masa arasında köprü)
        public DateTime OrderDate { get; set; } // Tarih/Saat
        public decimal TotalAmount { get; set; } // Toplam Tutar
        public double DiscountRate { get; set; } = 0; // İndirim Yüzdesi (Örn: 10)
        public decimal FinalAmount { get; set; }      // İndirimden sonraki son tutar

        // Bu siparişin içindeki ürünler listesi
        public List<OrderDetail> OrderDetails { get; set; }
        public bool IsPaid { get; set; } = false;
        public string OrderStatus { get; set; } = "Pending"; // Sipariş durumu
        public string PaymentMethod { get; set; } = "N/A"; // Ödeme yöntemi
        public bool IsDayClosed { get; set; } = false; // Gün sonu kapandı mı?
    }
}
