using IceTask2.Services.Storage;
using IceTask2.Services.Storage.impl;
using Microsoft.Extensions.Azure;

namespace IceTask2;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddAzureClients(azureclientBuilder => {
            azureclientBuilder.AddTableServiceClient(builder.Configuration.GetConnectionString("DataConnectionString"));
        });

        builder.Services.AddSingleton<TableService>();
        builder.Services.AddSingleton<ProductManager, ProductManagerImpl>();
        

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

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
            pattern: "{controller=ProductManager}/{action=Index}/{id?}");

        app.Run();
    }
}
