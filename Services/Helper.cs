using System.Collections;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace WebApi.Services;

public class Helper
{
    public static string RandomString(int len)
    {
        char[] arr = new char[len];
        Random rand = new Random();
        string pattern = "0123456789qwertyuiopasdfghjkl";
        for (int i = 0; i < len; i++)
        {
            arr[i] = pattern[rand.Next(0, pattern.Length)];
        }
        return string.Join(String.Empty, arr);

    }

    public static string Upload(IFormFile f, string root, int len = 32)
    {
        string ext = Path.GetExtension(f.FileName);
        string imageUrl = RandomString(len - ext.Length) + ext;
        using (Stream stream = new FileStream(Path.Combine(root, imageUrl), FileMode.Create))
        {
            f.CopyTo(stream);

        }
        return imageUrl;
    }

    public static string GenerateToken(IEnumerable<Claim> claims, IConfiguration configuration)
    {
        string secrectKey = configuration["Jwt:SecretKey"] ?? throw new Exception("Not found");
        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        SymmetricSecurityKey securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secrectKey));
        SigningCredentials credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
        JwtSecurityToken token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            signingCredentials: credentials,
            expires: DateTime.Now.AddDays(30)
        );
        return handler.WriteToken(token);

    }


    public static string GetFileUrl(string baseUrl , string filename)
    {
        return $"{baseUrl}/images/{filename}";
    }
}