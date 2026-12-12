using Microsoft.EntityFrameworkCore;

namespace NetBlox.Public.Web;

public static class Program
{
    private static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        string databaseName = "fulldb.db";

        builder.Services.AddDbContext<WebDatabase>(options => options.UseSqlite("Data Source=" + databaseName));
        builder.Services.AddControllers();
        builder.Services.AddRazorPages();

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }
        else
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseWhen(context => !context.Request.Path.StartsWithSegments("/api") && !context.Request.Path.StartsWithSegments("/res"), x =>
        {
            x.UseStatusCodePagesWithReExecute("/internal/Status/{0}");
        });

        app.UseHttpsRedirection();
        app.UseRouting();

        app.MapControllers();
        app.MapStaticAssets();
        app.MapRazorPages()
            .WithStaticAssets();

        app.Run();
    }
}