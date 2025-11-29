using ETicaret.Controllers;
using ETicaret.Data;
using ETicaret.Models;
using ETicaret.Services;
//using ETicaret.Services.Payments;
using FluentValidation;
using FluentValidation.AspNetCore;
using Iyzipay.Model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Net;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Kestrel ayarlarý
builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(IPAddress.Any, 5220);
});

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// DI (Dependency Injection)
builder.Services.AddSingleton<DatabaseManager>();
builder.Services.AddSingleton<ProductManager>();
builder.Services.AddSingleton<UserManager>();

//yeni ekledim 
builder.Services.AddHttpClient(); // HttpClient'ý DI container'a ekliyoruz

//builder.Services.AddControllersWithViews();

//Iyzico
//builder.Services.AddSingleton<IyzicoOptionsFactory>();
//builder.Services.AddScoped<IyzicoCheckoutService>();


// Controllers
builder.Services
    .AddControllers()
    .AddApplicationPart(typeof(OrderController).Assembly)
    .AddControllersAsServices();

// Logger
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

//// Swagger
///

//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(options =>
//{
//    options.SwaggerDoc("v1", new OpenApiInfo { Title = "ETicaret API", Version = "v1" });

//    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Name = "Authorization",
//        Type = SecuritySchemeType.ApiKey,
//        Scheme = "Bearer",
//        BearerFormat = "JWT",
//        In = ParameterLocation.Header,
//        Description = "JWT Token'ýnýzý 'Bearer {token}' formatýnda girin. Örnek: Bearer abcdef12345"
//    });

//    options.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            new string[] {}
//        }
//    });
//});

// JWT ayarlarý
var jwtKey = builder.Configuration["Jwt:SecretKey"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("My_Very_Secret_Key_For_JWT_0123456789!!!!..")),
        RoleClaimType = ClaimTypes.Role
    };
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login";
        options.LogoutPath = "/User/Logout";
        // Diðer ayarlar...
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();


// wwwroot
//app.UseDefaultFiles(new DefaultFilesOptions
//{
//    DefaultFileNames = new List<string>() // Boþ liste: index.html zorunlu deðil
//});
//app.UseStaticFiles();

//app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();


//// Swagger
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ETicaret API v1");
//        c.RoutePrefix = string.Empty; // http://localhost:5220/
//        //yeni eklediðim
//        //c.RoutePrefix = "swagger";
//    });
//}

////yeni ekledim yönlendirme saðlamasý için
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ETicaret API v1");
//        c.RoutePrefix = string.Empty;
//    });
//}

// Middleware
app.UseAuthentication();
app.UseAuthorization();


//son ekleme
// /index.html isteyenleri View'a yönlendir

app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.Equals("/index.html", StringComparison.OrdinalIgnoreCase) ||
        ctx.Request.Path.Equals("/index", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.Redirect("/Home/Index");
        return;
    }
    await next();
});

// app.UseRouting()'den sonra, MapControllerRoute'tan önce ekle
app.Use(async (ctx, next) =>
{
    var p = ctx.Request.Path.Value?.ToLowerInvariant();
    if (p == "/home/login.html" || p == "/home/login" || p == "/login.html" || p == "/user/login.html" || p == "/home/category/login.html" || p == "/cart/login.html")
    {
        ctx.Response.Redirect("/User/Login");
        return;
    }
    if (p == "/home/register.html" || p == "/home/register" || p == "/register.html" || p == "/user/register.html" || p == "/home/category/register.html" || p == "/cart/register.html")
    {
        ctx.Response.Redirect("/User/Register");
        return;
    }
    if (p == "/home/cart.html" || p == "/home/category/cart.html" || p == "/user/cart.html")
    {
        ctx.Response.Redirect("/Cart/Index");
        return;
    }
    if (p == "/manage" )
    {
        ctx.Response.Redirect("/Manage/Index");
        return;
    }


    await next();
});


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Controller'larý baðla
app.MapControllers();

// Uygulamayý çalýþtýr
app.Run();
