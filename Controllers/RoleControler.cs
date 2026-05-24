using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController, Route("api/[controller]")]
public class RoleController : BaseController
{
    RoleManager<IdentityRole> roleManager;
    public RoleController(RoleManager<IdentityRole> roleManager) => this.roleManager = roleManager;

    [HttpPost]
    public async Task<int> AddRole(Role obj)
    {
        if (ModelState.IsValid)
        {
            IdentityResult result = await roleManager.CreateAsync(new IdentityRole { Name = obj.Name });
            if (result.Succeeded)
            {
                return 1;
            }
        }
        return 0;
    }

    [HttpPost("user-role")]
    public ActionResult AddUserInRole(UserInRole obj)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { status = 400, message = "Thêm vai trò người dùng thất bại" });
        }
        Provider.UserRole.AddUserRole(obj);
        return Ok(new { status = 201, message = "Thêm vai trò người dùng thành công" });
        // return Ok(obj);
    }
}