using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.StaticFiles;

using DSharp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// TODO: AddDSharp()
builder.Services.AddLogging(logging =>
{
    logging.AddConsole(); // Add console logger
    // You can add other logging providers here
});
builder.Services.AddScoped<IDRenderer, DRenderer>();
//

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

//app.UseExtCore();
app.UseHttpsRedirection();

// for Three.js
var provider = new FileExtensionContentTypeProvider
{
    Mappings =
    {
        [".obj"] = "text/plain", // Add MIME type for .obj
        [".svg"] = "image/svg+xml" // Add MIME type for .svg
    }
};

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider,
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
        ctx.Context.Response.Headers.Pragma = "no-cache";
        ctx.Context.Response.Headers.Expires = "0";
    }
});
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();