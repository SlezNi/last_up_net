using ProjectNamespace.Services;
using ProjectNamespace.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);


// -- Added by assistant: session and cart services
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();
builder.Services.AddScoped<ProjectNamespace.Services.ICartService, ProjectNamespace.Services.SessionCartService>();
builder.Services.AddControllersWithViews();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// -- Added by assistant: use session
app.UseSession();


// -- Added by assistant: seed roles (ensure RoleManager<IdentityRole> registered)
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await ProjectNamespace.Data.RoleSeeder.SeedAsync(roleManager);
}

app.Run();
