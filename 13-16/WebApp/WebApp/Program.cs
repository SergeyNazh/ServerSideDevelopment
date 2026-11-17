using FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

var jwtOptions = builder.Configuration.GetRequiredSection(nameof(JwtOptions))
    .Get<JwtOptions>()!;

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(static options =>
    {
        options.Cookie.Name = "Auth";
        options.Cookie.HttpOnly = true;
        options.LoginPath = "/auth/sign-in";
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = false,
            RequireAudience = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = jwtOptions.SecurityKey,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddProblemDetails();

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

builder.Services.AddQuartz(quartzOptions =>
{
    quartzOptions
        .UsePersistentStore(storeBuilder => storeBuilder
            .UseSqlite(connectionString)
            .UseSystemTextJsonSerializer());
    quartzOptions
        .AddJob<SendMailNotificationsJob>(jobConfigurator => jobConfigurator
            .WithIdentity(nameof(SendMailNotificationsJob)));
    quartzOptions
        .AddTrigger<SendMailNotificationsJob>(triggerConfigurator => triggerConfigurator
            .WithIdentity(nameof(SendMailNotificationsJob) + "Trigger")
            .ForJob(nameof(SendMailNotificationsJob))
            .WithSimpleSchedule(simpleScheduleConfigurator => simpleScheduleConfigurator
                .WithInterval(TimeSpan.FromSeconds(20))
                .RepeatForever()));

    quartzOptions
        .AddJob<SendMailTodayStatisticsJob>(jobConfigurator => jobConfigurator
            .WithIdentity(nameof(SendMailTodayStatisticsJob)));
    quartzOptions
        .AddTrigger<SendMailTodayStatisticsJob>(triggerConfigurator => triggerConfigurator
            .WithIdentity(nameof(SendMailTodayStatisticsJob) + "Trigger")
            .ForJob(nameof(SendMailTodayStatisticsJob))
            .WithSimpleSchedule(simpleScheduleConfigurator => simpleScheduleConfigurator
                .WithInterval(TimeSpan.FromMinutes(1))
                .RepeatForever()));
});

builder.Services.AddQuartzHostedService(hostOptions =>
{
    hostOptions.WaitForJobsToComplete = true;
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();

builder.Services.AddMemoryCache();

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

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetRequiredSection(nameof(JwtOptions)));

var app = builder.Build();

var dbSeeder = app.Services.GetRequiredService<DbSeeder>();
await dbSeeder.SeedAsync();

app.UseExceptionHandler();
app.UseStaticFiles();
app.UseStatusCodePages();
app.UseRouting();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificationHub>("/notifications");

await app.RunAsync();
