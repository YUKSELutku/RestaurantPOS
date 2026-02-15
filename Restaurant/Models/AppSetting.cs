using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Models
{
    class AppSetting
    {
        public int Id { get; set; }
        public string Key { get; set; } // Örn: "IsStockTrackingEnabled"
        public string Value { get; set; } // Örn: "true"
    }
}
