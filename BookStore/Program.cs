
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using BookStore.Data;
using BookStore.Models;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");

if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}


builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);


builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Customer" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}


using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    // Đọc thông tin Admin từ User Secrets
    var adminUserName = builder.Configuration["AdminAccount:UserName"];
    var adminEmail = builder.Configuration["AdminAccount:Email"];
    var adminPassword = builder.Configuration["AdminAccount:Password"];

    if (string.IsNullOrWhiteSpace(adminUserName) ||
        string.IsNullOrWhiteSpace(adminEmail) ||
        string.IsNullOrWhiteSpace(adminPassword))
    {
        throw new InvalidOperationException("Chưa cấu hình đầy đủ thông tin tài khoản Admin.");
    }

    // Tìm tài khoản Admin theo UserName
    var admin = await userManager.FindByNameAsync(adminUserName);

    if (admin == null)
    {
        // Tạo tài khoản Admin nếu chưa tồn tại
        admin = new ApplicationUser
        {
            UserName = adminUserName,
            Email = adminEmail
        };

        var createResult = await userManager.CreateAsync(
            admin,
            adminPassword
        );

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                createResult.Errors.Select(e => e.Description)
            );

            throw new InvalidOperationException($"Không thể tạo tài khoản Admin: {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(admin,"Admin");

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(admin);

            throw new InvalidOperationException("Không thể gán Role Admin cho tài khoản.");
        }
    }
    else if (!await userManager.IsInRoleAsync(admin, "Admin"))
    {
        throw new InvalidOperationException(
            "Tài khoản đã tồn tại nhưng không có quyền Admin. " +
            "Không tự động nâng quyền tài khoản này.");
    }
}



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

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
