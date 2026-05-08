using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TarimETicaret.Data;
using TarimETicaret.Entity;

namespace TarimETicaret.Web.SeedData
{
    public static class SeedDataInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<AppDbContext>();

            // Rolleri oluştur
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Customer"))
                await roleManager.CreateAsync(new IdentityRole("Customer"));

            // Admin kullanıcı oluştur
            var adminUser = await userManager.FindByEmailAsync("admin@tarimticaret.com");
            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    UserName = "admin@tarimticaret.com",
                    Email = "admin@tarimticaret.com",
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.Now
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Kategoriler
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category
                    {
                        Name = "Toprak İşleme Ekipmanları",
                        Description = "Pulluklar, diskaro, rotavatör ve toprak işleme makineleri",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Category
                    {
                        Name = "Sulama Sistemleri",
                        Description = "Damlama, yağmurlama ve sulama ekipmanları",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Category
                    {
                        Name = "Yedek Parça",
                        Description = "Traktör ve tarım makineleri yedek parçaları",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Category
                    {
                        Name = "Makine Yağları",
                        Description = "Motor yağı, hidrolik yağ, şanzıman yağı",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Category
                    {
                        Name = "Hasat Ekipmanları",
                        Description = "Biçerdöver parçaları, orak makineleri, hasat ekipmanları",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Category
                    {
                        Name = "Gübreleme Ekipmanları",
                        Description = "Gübre serpme makineleri ve gübreleme sistemleri",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // Ürünler
            if (!await context.Products.AnyAsync())
            {
                var categories = await context.Categories.ToListAsync();

                var products = new List<Product>
                {
                    // Toprak İşleme
                    new Product
                    {
                        Name = "3'lü Kulaklı Pulluk",
                        Description = "Ağır hizmet tipi 3 kulaklı pulluk. 50-70 HP traktörler için uygundur. Yüksek karbonlu çelik gövde, ayarlanabilir kesme genişliği. Toprak altı işleme derinliği 30 cm'ye kadar.",
                        Price = 42500.00m,
                        StockQuantity = 8,
                        Brand = "AgriPro",
                        CategoryId = categories.First(c => c.Name == "Toprak İşleme Ekipmanları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Rotavatör 180 cm",
                        Description = "180 cm çalışma genişliğine sahip ağır tip rotavatör. 48 bıçaklı, dişli tahrikli. Toprak parçalama ve karıştırma için ideal. 60-90 HP traktörlerle uyumlu.",
                        Price = 58000.00m,
                        StockQuantity = 5,
                        Brand = "TarımTek",
                        CategoryId = categories.First(c => c.Name == "Toprak İşleme Ekipmanları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Diskaro 24 Diskli",
                        Description = "24 diskli offset diskaro. 610 mm disk çapı, yaylı emniyet sistemi. Anız parçalama ve toprak hazırlığı için ideal. 70-100 HP traktörlere uygun.",
                        Price = 75000.00m,
                        StockQuantity = 3,
                        Brand = "AgriPro",
                        CategoryId = categories.First(c => c.Name == "Toprak İşleme Ekipmanları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // Sulama Sistemleri
                    new Product
                    {
                        Name = "Damlama Sulama Seti - 1 Dönüm",
                        Description = "1 dönümlük arazi için komple damlama sulama seti. 16 mm ana boru, damlatıcılar, filtre, bağlantı elemanları dahil. Sebze ve meyve bahçeleri için ideal.",
                        Price = 3200.00m,
                        StockQuantity = 25,
                        Brand = "AquaFarm",
                        CategoryId = categories.First(c => c.Name == "Sulama Sistemleri").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Yağmurlama Tabancası - Uzun Menzil",
                        Description = "360 derece dönebilen uzun menzilli yağmurlama tabancası. 25-50 metre menzil, ayarlanabilir su debisi. Büyük tarla sulama işleri için uygundur.",
                        Price = 4800.00m,
                        StockQuantity = 15,
                        Brand = "AquaFarm",
                        CategoryId = categories.First(c => c.Name == "Sulama Sistemleri").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Dalgıç Pompa 3 HP",
                        Description = "3 HP güce sahip paslanmaz çelik dalgıç pompa. 80 metre derinliğe kadar çalışabilir. Kuyu ve sondajlardan su çekimi için ideal. Kuru çalışma korumalı.",
                        Price = 8500.00m,
                        StockQuantity = 10,
                        Brand = "HidroTek",
                        CategoryId = categories.First(c => c.Name == "Sulama Sistemleri").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // Yedek Parça
                    new Product
                    {
                        Name = "Traktör Hava Filtresi - Universal",
                        Description = "Universal tip traktör hava filtresi. Massey Ferguson, New Holland, Case ve John Deere modellerine uyumlu. Yüksek filtreleme kapasitesi.",
                        Price = 450.00m,
                        StockQuantity = 50,
                        Brand = "FiltroPro",
                        CategoryId = categories.First(c => c.Name == "Yedek Parça").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Hidrolik Hortum Seti",
                        Description = "3/8 inç yüksek basınç hidrolik hortum seti. 2 metre uzunluk, çelik örgülü. Rekor bağlantıları dahil. 350 bar çalışma basıncı.",
                        Price = 850.00m,
                        StockQuantity = 30,
                        Brand = "HidroTek",
                        CategoryId = categories.First(c => c.Name == "Yedek Parça").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Kulaklı Pulluk Ucu Takımı",
                        Description = "3'lü kulaklı pulluk için yedek uç takımı. Yüksek karbonlu boron çelik, uzun ömürlü. Sağ ve sol uçlar dahil.",
                        Price = 1200.00m,
                        StockQuantity = 40,
                        Brand = "AgriPro",
                        CategoryId = categories.First(c => c.Name == "Yedek Parça").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // Makine Yağları
                    new Product
                    {
                        Name = "Traktör Motor Yağı 15W-40 - 16 Litre",
                        Description = "Yüksek performanslı traktör motor yağı. 15W-40 viskozite, 16 litre teneke. Dizel motorlar için özel formül. API CI-4 / SL sertifikalı.",
                        Price = 2800.00m,
                        StockQuantity = 20,
                        Brand = "PetroAgri",
                        CategoryId = categories.First(c => c.Name == "Makine Yağları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Hidrolik Sistem Yağı - 16 Litre",
                        Description = "Tarım makineleri için özel hidrolik sistem yağı. ISO VG 46, 16 litre. Aşınma önleyici katkılı, yüksek termal stabilite.",
                        Price = 2200.00m,
                        StockQuantity = 18,
                        Brand = "PetroAgri",
                        CategoryId = categories.First(c => c.Name == "Makine Yağları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Şanzıman Yağı 80W-90 - 16 Litre",
                        Description = "Traktör şanzıman ve diferansiyel yağı. 80W-90, 16 litre. EP katkılı, dişli koruma formülü. GL-5 sertifikalı.",
                        Price = 2500.00m,
                        StockQuantity = 15,
                        Brand = "PetroAgri",
                        CategoryId = categories.First(c => c.Name == "Makine Yağları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // Hasat Ekipmanları
                    new Product
                    {
                        Name = "Ot Biçme Makinesi - Tamburlu",
                        Description = "165 cm çalışma genişliğine sahip tamburlu ot biçme makinesi. 4 tamburlu, çift bıçaklı sistem. Çayır ve yonca hasadı için ideal.",
                        Price = 38000.00m,
                        StockQuantity = 4,
                        Brand = "TarımTek",
                        CategoryId = categories.First(c => c.Name == "Hasat Ekipmanları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Balya Makinesi İpi - 20 kg",
                        Description = "Yüksek dayanıklılıklı balya makinesi ipi. 20 kg rulo, UV dayanımlı polipropilen. Tüm balya makineleriyle uyumlu.",
                        Price = 950.00m,
                        StockQuantity = 35,
                        Brand = "AgriPro",
                        CategoryId = categories.First(c => c.Name == "Hasat Ekipmanları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },

                    // Gübreleme Ekipmanları
                    new Product
                    {
                        Name = "Gübre Serpme Makinesi - 600 Litre",
                        Description = "600 litre hazneli çift diskli gübre serpme makinesi. 10-24 metre serpme genişliği, paslanmaz çelik hazne. PTO tahrikli.",
                        Price = 28000.00m,
                        StockQuantity = 6,
                        Brand = "TarımTek",
                        CategoryId = categories.First(c => c.Name == "Gübreleme Ekipmanları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Sırt Tipi İlaçlama Makinesi - 20 Litre",
                        Description = "20 litre kapasiteli motorlu sırt tipi ilaçlama makinesi. 2 zamanlı motor, 6-8 metre püskürtme mesafesi. Bahçe ve sera ilaçlaması için.",
                        Price = 4500.00m,
                        StockQuantity = 12,
                        Brand = "AquaFarm",
                        CategoryId = categories.First(c => c.Name == "Gübreleme Ekipmanları").Id,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }
        }
    }
}