using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController, Route("api/[controller]")]
public class AuthController : BaseController
{
    UserManager<IdentityUser> manager;
    SignInManager<IdentityUser> signIn;
    IConfiguration configuration;
    public AuthController(UserManager<IdentityUser> manager, SignInManager<IdentityUser> signIn, IConfiguration configuration)
    {
        this.manager = manager;
        this.signIn = signIn;
        this.configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<ActionResult<RegisterModel>> Register(RegisterModel obj)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        IdentityResult result = await manager.CreateAsync(new IdentityUser
        {
            UserName = obj.Username,
            Email = obj.Email
        }, obj.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);

        }
        return Ok(new { status = 201, message = "Đăng ký thành công" });
    }

    [Authorize]
    [HttpGet("profile")]
    public ActionResult profile()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role == "admin")
        {
            return Ok(new
            {
                UserName = User.FindFirstValue(ClaimTypes.Name),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role)
            });
        }
        return Ok(new
        {
            UserName = User.FindFirstValue(ClaimTypes.Name),
            Email = User.FindFirstValue(ClaimTypes.Email),
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginModel obj)
    {
        var user = await manager.FindByEmailAsync(obj.Email);
        if (user == null || !await manager.CheckPasswordAsync(user, obj.Password))
        {
            return Unauthorized("Invalid credentials");
        }
        List<Claim> claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, (await manager.GetRolesAsync(user)).FirstOrDefault() ?? "user")
        };

        var token = Helper.GenerateToken(claims, configuration);
        Response.Cookies.Append("token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, // true nếu HTTPS
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.Now.AddMinutes(60)
        });
        return Ok(new { status = 200, message = "Đăng nhập thành công", token = token });
    }

    [HttpPost("logout")]
    public async Task<ActionResult> Logout()
    {
        Response.Cookies.Delete("token");
        await signIn.SignOutAsync();
        return Ok(new { status = 200, message = "Đăng xuất thành công" });
    }
}

