using System;
using System.Collections.Generic;
using System.Text;

namespace TarimETicaret.Entity
{
    public class Cart : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        //Bir kullanıcının sadece bir sepeti olacak, sepet içerisinde birden fazla öge olacak. Bu da kullanıcı ve sepet arasında bire bir (1-1) ilişki kurulacak demektir.
    }
}
