using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<VeterinerKlinigi.Services.AsiServisi>();
builder.Services.AddScoped<VeterinerKlinigi.Services.RandevuServisi>();

builder.Services.AddDbContext<KlinikContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Klinik")));

builder.Services.AddDbContext<UyelikContext>(options =>
    options.UseSqlite("Data Source=uyelik.db"));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
}).AddEntityFrameworkStores<UyelikContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hesap/YetkiYok";
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication().AddBearerToken("KlinikMcp");
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("McpUye", policy => policy.AddAuthenticationSchemes("KlinikMcp")
        .RequireAuthenticatedUser().RequireRole("Üye"));
});
builder.Services.AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<VeterinerKlinigi.Services.KlinikAraclari>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KlinikContext>();
    db.Database.Migrate();
    var uyelik = scope.ServiceProvider.GetRequiredService<UyelikContext>();
    await uyelik.Database.EnsureCreatedAsync();
    await BaslangicVerileri.Hazirla(scope.ServiceProvider, app.Configuration, app.Environment);

}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapMcp("/mcp").RequireAuthorization("McpUye");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
