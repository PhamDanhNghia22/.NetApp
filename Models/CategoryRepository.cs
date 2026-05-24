using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Models;

public class CategoryRepository : BaseRepository
{
    public CategoryRepository(StoreContext context) : base(context)
    {
    }

    public async Task<List<Category>> GetCategories()
    {
        return await context.Categories.ToListAsync();
    }

    public async Task<int> Add(Category obj)
    {
        if (obj != null)
        {
            context.Categories.Add(obj);
            return await context.SaveChangesAsync();
        }
        return 0;
    }

    public Category? GetCategory(byte id)
    {
        return context.Categories.Find(id);
    }

    public int Update(Category obj)
    {
        context.Categories.Update(obj);
        return context.SaveChanges();
    }

    public async Task<int> Delete(byte id)
    {
        Category? obj = await context.Categories.FindAsync(id);
        if (obj != null)
        {
            context.Categories.Remove(obj);

        }
        return await context.SaveChangesAsync();
    }
}