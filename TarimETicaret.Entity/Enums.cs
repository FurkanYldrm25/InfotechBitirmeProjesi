using System;
using System.Collections.Generic;
using System.Text;

namespace TarimETicaret.Entity
{
    public enum OrderStatus
    {
        Pending,      // Beklemede
        Confirmed,    // Onaylandı
        Shipped,      // Kargoda
        Completed,    // Tamamlandı
        Cancelled     // İptal Edildi
    }
    public enum PaymentStatus
    {
        Pending,    // Beklemede
        Paid,       // Ödendi
        Refunded    // İade Edildi
    }
}
