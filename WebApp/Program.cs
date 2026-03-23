using Data.Constants;
using Data.DbContext;
using Data.Models.IdentityModels;
using Data.SeedHelpers;
using Hangfire;
using Hangfire.SqlServer;
using Infrastructre.AuthHelpers;
using Infrastructre.Config;
using Infrastructre.HangfireJobs;
using Infrastructre.Services.ApiServices.ApiPlacesService;
using Infrastructre.Services.ApiServices.JwtService;
using Infrastructre.Services.EmailService;
using Infrastructre.Services.FileService;
using Infrastructre.Services.MvcServices.ApplicationRoles;
using Infrastructre.Services.MvcServices.ApplicationUsers;
using Infrastructre.Services.MvcServices.BankAccountInfoService;
using Infrastructre.Services.MvcServices.Banners;
using Infrastructre.Services.MvcServices.Categories;
using Infrastructre.Services.MvcServices.Contents;
using Infrastructre.Services.MvcServices.Courses;
using Infrastructre.Services.MvcServices.Dashboards;
using Infrastructre.Services.MvcServices.Modules;
using Infrastructre.Services.MvcServices.Places;
using Infrastructre.Services.MvcServices.PlatformInfoService;
using Infrastructre.Services.MvcServices.Students;
using Infrastructre.Services.MvcServices.Subscriptions;
using Infrastructre.Services.MvcServices.UploadVideosService;
using Infrastructre.Services.NotificationService;
using Infrastructre.Services.PermissionService;
using Infrastructre.Services.SmsSenderService;
using Infrastructre.Settings;
using Infrastructure.ApiResources;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebApp.ApiMiddleware;
using WebApp.BackgroundServices;
using WebApp.LangHelpers;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Warning() // Default is Warning and above
    .MinimumLevel.Override("WebApp", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .WriteTo.File(Path.Combine(Directory.GetCurrentDirectory(), "Logs", "log-.txt"), rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//var remoteDevelopmentConnection = builder.Configuration.GetConnectionString("RemoteDevelopmentConnection");
//var productionConnection = builder.Configuration.GetConnectionString("ProductionConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(defaultConnectionString));

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 4L * 1024 * 1024 * 1024; // 4 GB
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 4L * 1024 * 1024 * 1024; // 4 GB
});

var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Keys", "firebase-adminsdk.json");
FirebaseInitializer.Initialize(jsonPath);

AddAuthSetup(builder);

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddControllersWithViews();

// Hangfire Configuration
builder.Services.AddHangfire(configuration => configuration
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(defaultConnectionString, new SqlServerStorageOptions
    {
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        UseRecommendedIsolationLevel = true
    }));

builder.Services.AddHangfireServer();

// Localization.
builder.Services.AddMvc()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "en", "ar" };

    var cultures = supportedCultures
        .Select(c =>
        {
            var culture = new CultureInfo(c);

            // Force dot as decimal separator
            culture.NumberFormat.NumberDecimalSeparator = ".";
            culture.NumberFormat.CurrencyDecimalSeparator = ".";

            return culture;
        })
        .ToList();

    options.DefaultRequestCulture = new RequestCulture("ar");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;

    options.RequestCultureProviders =
    [
        new ForceArIfNoCookieCultureProvider(), // Force "ar" on first visit for pages, skip APIs
        new CookieRequestCultureProvider(),     // Use if cookie is set
        new AcceptLanguageHeaderRequestCultureProvider() // Use for API or when needed
    ];
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

ConfigureSettings(builder);

AddServices(builder);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .PartManager.ApplicationParts.Add(new AssemblyPart(typeof(Program).Assembly));


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

AddSwaggerGenOptions(builder);

var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbSeeder.SeedAuthAsync(services);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

var localizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(localizationOptions);

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Use Hangfire dashboard only in development environment
if (app.Environment.IsDevelopment())
{
    app.UseHangfireDashboard();
}

app.UseMiddleware<ApiExceptionHandlingMiddleware>();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = new PathString("/uploads"),
});

app.UseStatusCodePagesWithReExecute("/Account/NotFoundPage");


app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

// Register Hangfire jobs
HangfireJobRegistrar.RegisterJobs(app.Services);

app.Run();

Log.CloseAndFlush();

void ConfigureSettings(WebApplicationBuilder builder)
{
    builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
    builder.Services.Configure<TweetSmsSettings>(builder.Configuration.GetSection("TweetSmsSettings"));
    builder.Services.Configure<LahzaSettings>(builder.Configuration.GetSection("LahzaSettings"));
}

void AddServices(WebApplicationBuilder builder)
{
    builder.Services.AddMemoryCache();

    builder.Services.AddSingleton<IOAuthRefreshTokenStatusService, OAuthRefreshTokenStatusService>();
    builder.Services.AddHostedService<GoogleOAuthRefreshTokenHealthService>();

    builder.Services.AddScoped<IFileService>(serviceProvider =>
    {
        var env = serviceProvider.GetRequiredService<IWebHostEnvironment>();

        return new FileService(env.ContentRootPath);
    });

    builder.Services.AddScoped<IJwtService, JwtService>();
    builder.Services.AddScoped<IPermissionService, PermissionService>();
    builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();

    builder.Services.AddScoped<ISmsSenderService, TweetSmsSender>();
    builder.Services.AddScoped<INotificationService, NotificationService>();

    // MVC services
    builder.Services.AddScoped<IApplicationUsersService, ApplicationUsersService>();
    builder.Services.AddScoped<IApplicationRolesService, ApplicationRolesService>();
    builder.Services.AddScoped<ICategoriesService, CategoriesService>();
    builder.Services.AddScoped<IBannersService, BannersService>();
    builder.Services.AddScoped<ICoursesService, CoursesService>();
    builder.Services.AddScoped<IModulesService, ModulesService>();
    builder.Services.AddScoped<IContentsService, ContentsService>();
    builder.Services.AddScoped<IPlatformInfoService, PlatformInfoService>();
    builder.Services.AddScoped<IStudentsService, StudentsService>();
    builder.Services.AddScoped<ISubscriptionsService, SubscriptionsService>();
    builder.Services.AddScoped<IBankAccountInfoService, BankAccountInfoService>();
    builder.Services.AddScoped<IUploadVideosService, UploadVideosService>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IPlacesService, PlacesService>();

    // API services
    builder.Services.AddScoped<Infrastructre.Services.ApiServices.OtpService.IOtpService, Infrastructre.Services.ApiServices.OtpService.OtpService>();

    builder.Services.AddScoped<Infrastructre.Services.ApiServices.UserDeviceService.IUserDeviceService, Infrastructre.Services.ApiServices.UserDeviceService.UserDeviceService>();
    builder.Services.AddScoped<Infrastructre.Services.ApiServices.LocationService.ILocationService, Infrastructre.Services.ApiServices.LocationService.LocationService>();
    builder.Services.AddScoped<Infrastructre.Services.ApiServices.StudentProfileService.IStudentProfileService, Infrastructre.Services.ApiServices.StudentProfileService.StudentProfileService>();

    builder.Services.AddScoped<Infrastructre.Services.ApiServices.StudentAccountService.IStudentAccountService, Infrastructre.Services.ApiServices.StudentAccountService.StudentAccountService>();

    builder.Services.AddScoped<Infrastructre.Services.ApiServices.PaymentServices.IPaymentProcessor, Infrastructre.Services.ApiServices.PaymentServices.LahzaPaymentProcessor>();
    builder.Services.AddScoped<Infrastructre.Services.ApiServices.SubscriptionService.ISubscriptionService, Infrastructre.Services.ApiServices.SubscriptionService.SubscriptionService>();

    builder.Services.AddScoped<Infrastructre.Services.ApiServices.CategoryService.ICategoryService, Infrastructre.Services.ApiServices.StageService.CategoryService>();
    builder.Services.AddScoped<Infrastructre.Services.ApiServices.StudentHomeService.IStudentHomeService, Infrastructre.Services.ApiServices.StudentHomeService.StudentHomeService>();
    builder.Services.AddScoped<Infrastructre.Services.ApiServices.CourseService.ICourseService, Infrastructre.Services.ApiServices.CourseService.CourseService>();

    builder.Services.AddScoped<Infrastructre.Services.ApiServices.PlatformInfoService.IPlatformInfoService, Infrastructre.Services.ApiServices.PlatformInfoService.PlatformInfoService>();
    builder.Services.AddScoped<Infrastructre.Services.ApiServices.BankAccountInfoService.IBankAccountInfoService, Infrastructre.Services.ApiServices.BankAccountInfoService.BankAccountInfoService>();
    builder.Services.AddScoped<IApiPlacesService, ApiPlacesService>();

    //  ”ÃÌ· SmtpSettings „‰ appsettings.json
    builder.Services.Configure<SmtpSettings>(
        builder.Configuration.GetSection("SmtpSettings"));

    builder.Services.AddTransient<IEmailSender, EmailSender>();

}


void AddAuthSetup(WebApplicationBuilder builder)
{
    builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(
        IdentityOptionsSetup.ConfigureIdentityOptions)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddErrorDescriber<LocalizedIdentityErrorDescriber>()
    .AddDefaultTokenProviders();

    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(3);
        options.LogoutPath = "/Account/Logout";
        options.SlidingExpiration = true; // Refresh expiration if the user is active
        options.Cookie.Name = "AcademyAppAuthCookie";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.None; // Use Always in production
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ReturnUrlParameter = "returnUrl";
        options.Events.OnValidatePrincipal = async context =>
        {
            await SecurityStampValidator.ValidatePrincipalAsync(context);

            if (context.Principal == null)
            {
                return;
            }

            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            var userPrincipal = context.Principal;

            var user = await userManager.GetUserAsync(userPrincipal);

            if (user == null || !user.IsActive || user.IsDeleted)
            {
                // Force sign out
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync();
            }
        };
    });

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        var jwtConfig = builder.Configuration.GetSection("JwtSettings");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtConfig["Issuer"],
            ValidAudience = jwtConfig["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["SecretKey"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                if (context.Principal == null)
                {
                    return;
                }

                var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
                var userPrincipal = context.Principal;

                var user = await userManager.GetUserAsync(userPrincipal);

                if (user == null || !user.IsActive)
                {
                    context.HttpContext.Items["AuthFailReason"] = "UserInactive";
                    context.Fail(ApiResources.UnauthorizedInactiveUser);

                    return;
                }

                if (user.IsDeleted)
                {
                    context.HttpContext.Items["AuthFailReason"] = "UserDeleted";
                    context.Fail(ApiResources.AccountDeleted);

                    return;
                }

                var claimStamp = userPrincipal.FindFirstValue("security_stamp");
                var currentStamp = await userManager.GetSecurityStampAsync(user);

                if (claimStamp != currentStamp)
                {
                    context.HttpContext.Items["AuthFailReason"] = "SecurityStampMismatch";
                    context.Fail(ApiResources.SessionInvalidated);

                    return;
                }
            },

            OnChallenge = context =>
            {
                // Customize the response if authentication failed *after* token validation
                if (context.AuthenticateFailure != null && context.HttpContext.Items.ContainsKey("AuthFailReason"))
                {
                    context.HandleResponse(); // Suppress the default behavior

                    var reason = context.HttpContext.Items["AuthFailReason"] as string;
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                    switch (reason)
                    {
                        case "UserInactive":
                            context.Response.Headers.Append("X-Auth-Error", "User-Inactive");
                            break;
                        case "UserDeleted":
                            context.Response.Headers.Append("X-Auth-Error", "User-Deleted");
                            break;
                        case "SecurityStampMismatch":
                            context.Response.Headers.Append("X-Auth-Error", "Session-Expired");
                            break;
                        default:
                            context.Response.Headers.Append("X-Auth-Error", "Unauthorized");
                            break;
                    }

                    context.Response.ContentType = "application/json";
                    var response = new { error = context.Response.Headers["X-Auth-Error"].ToString() };

                    return context.Response.WriteAsync(JsonSerializer.Serialize(response));
                }

                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                var endpoint = context.HttpContext.GetEndpoint();
                var allowAnonymous = endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null;

                if (context.Exception is SecurityTokenExpiredException && !allowAnonymous)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.Headers.Append("Token-Expired", "true");

                    context.Response.ContentType = "application/json";
                    return context.Response.WriteAsync(JsonSerializer.Serialize(new
                    {
                        message = "Token expired",
                        errorCode = "TOKEN_EXPIRED"
                    }));
                }

                return Task.CompletedTask;
            }
        };
    });

    builder.Services.AddAuthorization(options =>
    {
        foreach (var permission in PermissionNames.AllPermissions)
        {
            options.AddPolicy(permission, policy =>
                policy.Requirements.Add(new PermissionRequirement(permission)));
        }
    });
}

void AddSwaggerGenOptions(WebApplicationBuilder builder)
{
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(option =>
    {
        option.SwaggerDoc("v1",
            new OpenApiInfo
            {
                Title = "AcademyApi",
                Version = "v1"
            });

        option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "Enter your JWT token",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = JwtBearerDefaults.AuthenticationScheme
        });

        option.AddSecurityRequirement(
            new OpenApiSecurityRequirement
            {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme,
                    }
                },
                Array.Empty<string>()
            }
            });
    });
}

/*
 1 - add reset password feature
 2 - edit the vereficatins ui
 3 - imp landing page
 4 - edit gender / Role select menu (UI)
 */