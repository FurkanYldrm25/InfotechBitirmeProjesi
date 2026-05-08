using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TarimETicaret.Entity;

namespace TarimETicaret.Data
{
    /*Data katmanı Entity katmanında oluşturduğumuz ögelerin veritabanındaki ekleme, silme, güncelleme ve sorgulama gibi hareketlerini yönetmek için kullanılır. Yani kodun veritabanıyla el sıkıştığı katmandır diyebiliriz.
     Bizim projemizde üç yapı halinde oluşturulacaktır:
    
    - AppDbContext: Bu sınıf Entity'ler ile veritabanındaki tablolar arasında köprü vazifesi görecektir. Tablolar arası ilişkiler, bağlantı bilgileri gibi veriler burada tutulacak; entityler, tablolar halinde burada modellenecektir.
        
    - Generic Repository Pattern: Her tablo veya her kayıt için yukarıda bahsedilen ekleme, silme, güncelleme, sorgulama işlemleri yapılacaktır. Bu işlemlerin her tablo için tekrar tekrar kodlanması kod karmaşası oluşturacak, dolayısıyla da verimli olmayacaktır. Generic Repository tam olarak bu soruna çözüm getirir. Generic Repository bu işlemler için genel bir şablon çizer, bu şablon içerisine de istenen entity verilerek o entity için gereken işlemler yapılır. Bu sayede kod tekrarının önüne geçilerek SOLID prensiplerinden "Don't Repeat Yourself" prensibine uyulmuş olur.
    
    - Migrations: 
     */
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        //Yapıcı (Constructor fonksiyon) tanımlanır. Bu fonksiyon Program.cs den gelen veritabanı ayarlarını EF Core' un Dbcontext sınıfına iletir. İletilen bu bilgi sayesinde de veritabanı bağlantısı kurulmuş olur.
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        //Entityler buraya girilir, veritabanındaki tablo karşılıklarıdır.

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            //Bu fonksiyon araştırılacak, veritabanı tablolarını oluşturmak için herhalde

            //Product - Category İlişkisi
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            //Restrict ifadesi, eğer bağımlı kayıt varsa silmeye müsaade etmez.
            //Örneğin kategoriye kayıtlı ürün varsa kategorinin silinmesine izin verilmez


            //Yapı Detaylıca araştırılacak

            //Category - Alt Kategori Yapısı
            builder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            //Cart - AppUser İlişkisi (1-1)
            builder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);


            //CartItem - Cart İlişkisi
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            //CartItem - Product İlişkisi
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            //Order - User İlişkisi
            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //OrderItem - Order İlişkisi
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            //OrderItem - Product İlişkisi
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            //Payment - Order Bire Bir İlişkisi (1-1)
            builder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithOne(o => o.Payment)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            //Decimal Hassasiyeti
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasColumnType("decimal(18,2)");

        }
    }
}
