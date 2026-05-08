using TarimETicaret.Entity;

namespace TarimETicaret.Business.Abstract
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        //Admin tarafı için aktif ve pasif tüm kategorileri getirir.
        Task<IEnumerable<Category>> GetActiveCategoriesAsync();
        //Kullanıcılar için yalnızca aktif kategorileri listeler
        Task<IEnumerable<Category>> GetMainCategoriesAsync();
        //Ana kategorileri yani üst kategorisi bulunmayanları getirir.
        Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
        //Bir kategoriye bağlı alt kategorileri getirir.
        Task<Category?> GetCategoryByIdAsync(int id);
        Task AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
    }
}
