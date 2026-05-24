using System.Text;
// using Microsoft.Extensions.AI;
// using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

// using Microsoft.OpenApi;




// using Microsoft.OpenApi.Models;
using WebApi.Models;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);




// builder.Services.AddHttpClient<GroqService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<Provider>();

builder.Services.AddDbContext<StoreContext>(p =>
    p.UseSqlServer(builder.Configuration.GetConnectionString("Store"))
);
// builder.Services.AddDbContext<AuthContext>(p =>
//     p.UseSqlServer(builder.Configuration.GetConnectionString("Store")));
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<StoreContext>().AddDefaultTokenProviders();

string secretKey = builder.Configuration.GetValue<string>("Jwt:SecretKey") ?? "";
builder.Services.AddAuthentication(p =>
{
    p.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(p =>
{
    p.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey)),
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    p.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["token"];
            return Task.CompletedTask;
        }
    };
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
}); // Định nghĩa chính sách CORS cho phép Angular frontend truy cập API



builder.Services.Configure<AppSetting>(builder.Configuration.GetSection("AppSetting"));


builder.Services.AddControllers();
// builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option=>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});


var app = builder.Build();
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    // app.UseSwaggerUI();

    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseStaticFiles();
app.UseCors("AllowAll"); // Sử dụng chính sách CORS đã định nghĩa
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();
// app.MapGet("/", () => "Hello World!");

app.Run();
