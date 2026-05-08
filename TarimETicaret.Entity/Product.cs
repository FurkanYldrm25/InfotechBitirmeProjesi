using System;
using System.Collections.Generic;
using System.Text;

namespace TarimETicaret.Entity
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public string? Brand { get; set; }

        //Ürün - Kategori İlişkisi
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!; //EF Core ilişkiyi buradan kurar.
        //Ürünün mutlaka kategorisi olmalıdır

        //Bir ürün birden fazla sepette olabilir
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
