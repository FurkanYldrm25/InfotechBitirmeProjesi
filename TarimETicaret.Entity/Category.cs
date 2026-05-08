namespace TarimETicaret.Entity
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!; // Bu alan boş bırakılmayacak diye değişkene bildirilir.
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        //Üst - Alt Kategori İlişkisi
        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();

        //Bir kategorinin birden fazla ürünü olabilir
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
