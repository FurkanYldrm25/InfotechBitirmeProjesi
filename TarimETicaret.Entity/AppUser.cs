using Microsoft.AspNetCore.Identity;

namespace TarimETicaret.Entity
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //Kullanıcının bir sepeti ve birden fazla siparişi olabilir
        public Cart? Cart { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
