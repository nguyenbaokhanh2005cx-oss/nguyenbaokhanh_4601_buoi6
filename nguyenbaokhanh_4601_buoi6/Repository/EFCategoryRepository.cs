using Microsoft.EntityFrameworkCore;
using nguyenbaokhanh_4601_buoi6.Models;

namespace nguyenbaokhanh_4601_buoi6.Repository;

public class EFCategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public EFCategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories.SingleOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Category?> GetByIdWithProductsAsync(int id)
    {
        return await _context.Categories.Include(c => c.Products)
            .SingleOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteWithProductsAsync(int id)
    {
        var category = await _context.Categories.Include(c => c.Products)
            .SingleOrDefaultAsync(c => c.Id == id);
        if (category != null)
        {
            if (category.Products.Count > 0)
            {
                _context.Products.RemoveRange(category.Products);
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
