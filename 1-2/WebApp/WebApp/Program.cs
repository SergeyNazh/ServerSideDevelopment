using WebApp.Services.Contacts;
using WebApp.Services.News;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IContactsService, ArrayContactsService>();
builder.Services.AddSingleton<INewsService, JsonNewsService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

await app.RunAsync();
