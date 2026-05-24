
namespace WebApi.Models;

public class Provider : BaseProvider
{
    public Provider(IHttpContextAccessor accessor) : base(accessor)
    {
    }

    CategoryRepository? category;
    ProductRepository? product;
    UserRoleRepository? userRole;


    public CategoryRepository Category => category ??= new CategoryRepository(Context);
    public ProductRepository Product => product ??= new ProductRepository(Context);

    public UserRoleRepository UserRole => userRole ??= new UserRoleRepository(Context);

}