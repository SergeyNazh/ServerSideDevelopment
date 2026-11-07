using FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Quartz;
using WebApp.Data;
using WebApp.Data.Enums;
using WebApp.Hubs.Notification;
using WebApp.Jobs;
using WebApp.Options;
using WebApp.PipelineBehaviors;
using WebApp.Services;
using WebApp.Services.Contacts;
using WebApp.Services.Files;
using WebApp.Services.Hash;
using WebApp.Services.Mail;
using WebApp.Services.Notification;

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

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ModeratorOnly", policyBuilder => policyBuilder
            .RequireAuthenticatedUser()
            .RequireRole(Roles.ModeartorRoleName));

builder.Services.AddMediatR(static options => options
    .RegisterServicesFromAssemblyContaining<Program>()
    .AddOpenBehavior(typeof(ValidationBehavior<,>)));

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

var connectionString = builder.Configuration.GetConnectionString("SQlite")!;

builder.Services.AddDbContextPool<AppDbContext>(options => options
    .UseSqlite(connectionString)
    .UseSnakeCaseNamingConvention());

builder.Services.AddQuartz(quartzOptions => quartzOptions
    .UsePersistentStore(storeBuilder => storeBuilder
        .UseSqlite(connectionString)
        .UseSystemTextJsonSerializer())
    .AddJob<SendMailNotificationsJob>(jobConfigurator => jobConfigurator
        .WithIdentity(nameof(SendMailNotificationsJob)))
    .AddTrigger<SendMailNotificationsJob>(triggerConfigurator => triggerConfigurator
        .WithIdentity(nameof(SendMailNotificationsJob) + "Trigger")
        .ForJob(nameof(SendMailNotificationsJob))
        .WithSimpleSchedule(simpleScheduleConfigurator => simpleScheduleConfigurator
            .WithInterval(TimeSpan.FromSeconds(20))
            .RepeatForever())));

builder.Services.AddQuartzHostedService(hostOptions =>
{
    hostOptions.WaitForJobsToComplete = true;
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddSingleton<IContactsService, ArrayContactsService>();
builder.Services.AddSingleton<IHashService, MD5HashService>();
builder.Services.AddSingleton<IFileStore, LocalFolderFileStore>();
builder.Services.AddSingleton<IMailService, SmtpMailService>();
builder.Services.AddSingleton<IConnectionsTracker, HubConnectionsTracker>();
builder.Services.AddScoped<INotificationService, HubAndDbNotificationService>();

builder.Services.AddSingleton<DbSeeder>();

builder.Services.Configure<ArticlesPageOptions>(
    builder.Configuration.GetRequiredSection(nameof(ArticlesPageOptions)));

builder.Services.Configure<SmtpOptions>(
    builder.Configuration.GetRequiredSection(nameof(SmtpOptions)));

var app = builder.Build();

var dbSeeder = app.Services.GetRequiredService<DbSeeder>();
await dbSeeder.SeedAsync();

app.UseExceptionHandler("/error");
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificationHub>("/notifications");

await app.RunAsync();
