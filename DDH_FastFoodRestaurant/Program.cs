using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DDH_FastFoodRestaurant.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<DDH_FastFoodRestaurantContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DDH_FastFoodRestaurantContext") ?? throw new InvalidOperationException("Connection string 'DDH_FastFoodRestaurantContext' not found.")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
