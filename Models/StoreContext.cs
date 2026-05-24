using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Models;

public class StoreContext : IdentityDbContext<
    IdentityUser,                     // User type
    IdentityRole,                     // Role type
    string,                           // Key type
    IdentityUserClaim<string>,
    UserInRole,                       // Custom UserRole
    IdentityUserLogin<string>,
    IdentityRoleClaim<string>,
    IdentityUserToken<string>>
{
    public StoreContext(DbContextOptions options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Size> Sizes {get;set;}
    public DbSet<ProductSize> productSizes{get;set;}

    public DbSet<UserInRole> userInRoles { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<UserInRole>()
        .Property(x => x.IsDeleted)
        .HasDefaultValue(false);

        builder.Entity<ProductSize>()
        .HasOne(ps => ps.Product)
        .WithMany(p => p.ProductSize)
        .HasForeignKey(ps => ps.ProductId);

        builder.Entity<ProductSize>()
        .HasOne(ps => ps.Size)
        .WithMany()
        .HasForeignKey(ps => ps.SizeId);
    }

}