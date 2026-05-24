using Microsoft.AspNetCore.Identity;

namespace WebApi.Models;


public class UserInRole : IdentityUserRole<string>
{
    public bool IsDeleted { get; set; } = false;

}