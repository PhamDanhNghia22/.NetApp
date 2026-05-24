using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Models;

public class ProductRepository : BaseRepository
{
    public ProductRepository(StoreContext context) : base(context)
    {
    }

    public async Task<List<Product>> GetProducts()
    {
        return await context.Products.Include(p => p.Category).ToListAsync();
    }
    
    public List<Product> GetNewProducts()
    {
        return context.Products.OrderByDescending(p => p.Id).Take(5).ToList();
    }

    public Product? GetProduct(int id)
    {
    return context.Products.Include(p => p.Category).Include(p => p.ProductSize).ThenInclude(ps => ps.Size).FirstOrDefault(p => p.Id == id);
    }
    public async Task<int> Add(Product obj)
    {
        context.Products.Add(obj);
        return await context.SaveChangesAsync();

    }

    public int Update(Product obj)
    {
        context.Products.Update(obj);
        return context.SaveChanges();
    }

    public async Task<int> Delete(int id)
    {
        Product? product = context.Products.Find(id);
        if (product != null)
        {
            var productSize = context.productSizes.Where(x => x.ProductId == product.Id).ToList();
            if(productSize.Any())
            {
                context.productSizes.RemoveRange(productSize);
                // await context.SaveChangesAsync();
            }
            context.Products.Remove(product);
            return await context.SaveChangesAsync();
        }
        return 0;

    }
    public async Task<List<Size>> GetAllSize()
    {
        return await context.Sizes.ToListAsync();
    }

    public async Task<int> AddSize(Size obj)
    {
        context.Sizes.Add(obj);
        return await context.SaveChangesAsync();
    }

    public async Task<int> DeleteSize(int id)
    {
        Size? obj = context.Sizes.Find(id);
        if (obj != null)
        {
            context.Sizes.Remove(obj);
            return await context.SaveChangesAsync();
        }
        return 0;
    }

    public async Task<List<ProductSize>> GetProductSize(int id)
    {
        return await context.productSizes.Where(x=>x.ProductId == id && x.isChecked).ToListAsync();
    }

    public async Task<int> AddProductSize(ProductSize obj)
    {
        return await context.Database.ExecuteSqlRawAsync("EXEC AddProductSize @sizeId,@productId", new SqlParameter[]
            {
                new SqlParameter("@sizeId", obj.SizeId),
                new SqlParameter("@productId", obj.ProductId)
            });
    }
}