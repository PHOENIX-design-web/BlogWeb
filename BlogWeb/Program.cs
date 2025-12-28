using BlogWeb.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddIdentity<IdentityUser, IdentityRole>(Options =>
{
    Options.Password.RequireNonAlphanumeric = true;
    Options.Password.RequiredLength = 7;
    Options.Password.RequireUppercase = true;
    Options.Password.RequireLowercase = true;
    Options.Password.RequireDigit = true;
}).AddEntityFrameworkStores<AppDbContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Auth/AccessDenied";
    options.LoginPath = "/Auth/Login"; 
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var _usermaneger = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var _rolmaneger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string adminEmail = "admin@gmail.com";
    string adminPassword = "admin";
    var existingAdminRole = await _rolmaneger.FindByNameAsync("Admin");
    if (existingAdminRole == null)
    {
        await _rolmaneger.CreateAsync(new IdentityRole("Admin"));
    }
    var exsistingAdminUser = await _usermaneger.FindByEmailAsync(adminEmail);
    if (exsistingAdminUser == null)
    {
        var adminuser = new IdentityUser { UserName = adminEmail, Email = adminEmail };
        await _usermaneger.CreateAsync(adminuser, adminPassword);
        await _usermaneger.AddToRoleAsync(adminuser , "Admin");
    }

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseRouting();

    app.UseAuthorization();

    app.MapStaticAssets();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Post}/{action=Index}/{id?}")
        .WithStaticAssets();


    app.Run();
}
