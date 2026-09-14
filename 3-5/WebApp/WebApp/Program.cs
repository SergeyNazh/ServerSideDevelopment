using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Options;
using WebApp.Services;
using WebApp.Services.Contacts;
using WebApp.Services.Hash;
using WebApp.Services.News;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(static options =>
    {
        options.Cookie.Name = "Auth";
        options.Cookie.HttpOnly = true;
        options.LoginPath = "/auth/sign-in";
    });

builder.Services.AddMediatR(static options => options
    .RegisterServicesFromAssemblyContaining<Program>());

var connectionString = builder.Configuration.GetConnectionString("SQlite")!;

builder.Services.AddDbContextPool<AppDbContext>(options => options
    .UseSqlite(connectionString)
    .UseSnakeCaseNamingConvention());

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddSingleton<IContactsService, ArrayContactsService>();
builder.Services.AddSingleton<INewsService, JsonNewsService>();
builder.Services.AddSingleton<IHashService, MD5HashService>();

builder.Services.AddSingleton<DbSeeder>();

builder.Services.Configure<ArticlesPageOptions>(
    builder.Configuration.GetRequiredSection(nameof(ArticlesPageOptions)));

var app = builder.Build();

var dbSeeder = app.Services.GetRequiredService<DbSeeder>();
await dbSeeder.SeedAsync();

app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
