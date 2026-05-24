namespace WebApi.Models;

public abstract class BaseProvider
{
    IHttpContextAccessor accessor;
    StoreContext? context;
    public BaseProvider(IHttpContextAccessor accessor) => this.accessor = accessor;

    protected StoreContext Context => context ??= accessor.HttpContext?.RequestServices.GetRequiredService<StoreContext>() ?? throw new Exception("Not found");
}