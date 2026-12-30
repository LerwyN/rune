using Amazon.Runtime;
using Amazon.S3;
using Microsoft.AspNetCore.Identity;
using RUNE.Database;
using RUNE.Models;
using RUNE.Metadata;
using RUNE.Repository;
using RUNE.Services;
using RUNE.Services.Implementations;
using RUNE.Services.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
    options.ModelMetadataDetailsProviders.Add(new GameSystemRequirementValidationMetadataProvider()));

// Veritabanı
builder.Services.AddRuneDatabase(builder.Configuration, builder.Environment);
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<TurkishIdentityErrorDescriber>();
builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ApplicationUserClaimsPrincipalFactory>();
builder.Services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();

// Depolar
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IStorefrontRepository, StorefrontRepository>();

// Servisler
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IHomeCatalogService, HomeCatalogService>();
builder.Services.AddScoped<IGameQueryService, GameQueryService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
builder.Services.AddScoped<IAdminGameService, AdminGameService>();
builder.Services.AddScoped<IAdminHomeContentService, AdminHomeContentService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<IImageStorageService, ImageStorageService>();
builder.Services.AddScoped<IVideoStorageService, VideoStorageService>();

var endpoint = builder.Configuration["AWS_ENDPOINT_URL_S3"];
var accessKey = builder.Configuration["AWS_ACCESS_KEY_ID"];
var secretKey = builder.Configuration["AWS_SECRET_ACCESS_KEY"];
if (!string.IsNullOrWhiteSpace(endpoint)
    && !string.IsNullOrWhiteSpace(accessKey)
    && !string.IsNullOrWhiteSpace(secretKey))
{
    builder.Services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(
        new BasicAWSCredentials(accessKey, secretKey),
        new AmazonS3Config
        {
            ServiceURL = endpoint,
            AuthenticationRegion = builder.Configuration["AWS_REGION"] ?? "us-east-2",
            ForcePathStyle = true,
        }));
}


var app = builder.Build();

if (args.Contains("--export-storefront-snapshot", StringComparer.Ordinal))
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var snapshotPath = Path.Combine(
        app.Environment.ContentRootPath,
        "Database",
        "SeedData",
        "development-storefront.json");
    await DevelopmentStoreSnapshotExporter.ExportAsync(context, snapshotPath);
    return;
}

await app.Services.GetRequiredService<IDatabaseInitializer>().InitializeAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Admin}/{action=Index}/{id?}");
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.Run();







