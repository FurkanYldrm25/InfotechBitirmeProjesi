using System;
using System.Collections.Generic;
using System.Text;

namespace TarimETicaret.Entity
{
    public class CartItem : BaseEntity
    {
        public int Quantity { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public int ProductId { get; set; }
        //Id'ler veritabanında hangi ögenin, bu satır için hangi ürünün olduğunu belirler. Çünkü veritabanında Id sütunu benzersiz, dolayısıyla her öge için farklıdır. FK ilişkisini de bu Id'ler sağlar.
        public Product Product { get; set; } = null!;
        //Ögenin ya da bu satır için ürünün tüm detaylarına bu nesne üzerinden ulaşılır. Bu nesne üzerinden bir bilgi çağrıldığında EF Core bu nesne üzerinden ilgili bilgiyi bulur ve iletir. Buna "Navigation Property" denir.
    }
}
