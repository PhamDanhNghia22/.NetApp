using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Models;

public class UserRoleRepository : BaseRepository
{
    public UserRoleRepository(StoreContext context) : base(context) { }

    public int AddUserRole(UserInRole obj)
    {
        context.Database.ExecuteSqlRaw("EXEC AddUserInRole @UserId, @RoleId",new SqlParameter[]
        {
            new SqlParameter("@UserId", obj.UserId),
            new SqlParameter("@RoleId", obj.RoleId)
        });
        
        return 0;
    }

    public List<UserInRole> GetUserRoles(string id)
    {
        return context.userInRoles.Where(ur=>ur.UserId==id && !ur.IsDeleted).ToList();
    }
}