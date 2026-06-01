using nguyenbaokhanh_4601_buoi6.Models;

namespace nguyenbaokhanh_4601_buoi6.Repository;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category?> GetByIdWithProductsAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteWithProductsAsync(int id);
}
