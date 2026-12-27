using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Persist Data Protection keys so session cookies survive redeployments
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo("/tmp/dataprotection-keys"))
    .SetApplicationName("CryptoCoin");

var cs = Environment.GetEnvironmentVariable("ConnectionStrings__cs") 
         ?? builder.Configuration.GetConnectionString("cs");
builder.Services.AddDbContext<Mydbcontext>(a => a.UseNpgsql(cs));
builder.Services.AddTransient<EmailService>();
builder.Services.AddTransient<SmsService>();
builder.Services.AddSession();
var app = builder.Build();
app.UseSession();

// Auto create database tables on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Mydbcontext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    if (!db.Users.Any(u => u.Email == "admin@cryptocoin.com"))
    {
        db.Users.Add(new WebApplication1.Models.UsersModel
        {
            Name = "Admin",
            Email = "admin@cryptocoin.com",
            Password = "Admin@123",
            Gender = "Male",
            Contact = "0000000000",
            PostalCode = "00000",
            Address = "Admin HQ",
            Status = "Admin",
            AccountNumber = "000000000000",
            Balance = 0
        });
        db.SaveChanges();
    }
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
