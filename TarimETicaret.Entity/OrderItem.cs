using System;
using System.Collections.Generic;
using System.Text;

namespace TarimETicaret.Entity
{
    public class OrderItem : BaseEntity
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        //Ürünün sipariş anındaki birim fiyatı burada saklanır. Ürün satış fiyatı daha sonra değişse bile verilen bu sipariş için sabit kalacağından burada saklanması yerinde olacaktır.

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
