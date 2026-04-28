using web.Services;
using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IUserProgressService, HttpUserProgressService>();
builder.Services.AddHttpClient<IUserProgressService, HttpUserProgressService>(client =>
{
    client.BaseAddress = new Uri("https://aposporic-lelah-microclimatic.ngrok-free.dev/gabriel/");
    client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

builder.Services.AddHttpClient<ITiendaService, TiendaService>(client =>
{
    client.BaseAddress = new Uri("https://aposporic-lelah-microclimatic.ngrok-free.dev/luis/");
    client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

builder.Services.AddHttpClient<IPostulantService, PostulantService>(client =>
{
    client.BaseAddress = new Uri("https://aposporic-lelah-microclimatic.ngrok-free.dev/aaron/");
    client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

builder.Services.AddHttpClient<IRegistrarUsuariosService, RegistrarUsuariosService>(client =>
{
    client.BaseAddress = new Uri("https://aposporic-lelah-microclimatic.ngrok-free.dev/juan/");
    client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

builder.Services.AddHttpClient<ILoginServices, LoginServices>(client =>
{
    client.BaseAddress = new Uri("https://aposporic-lelah-microclimatic.ngrok-free.dev/oscar/");
    client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
})
.ConfigurePrimaryHttpMessageHandler(() =>
    new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.UseSession();

var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".data"] = "application/octet-stream";
provider.Mappings[".wasm"] = "application/wasm";
app.UseStaticFiles(new StaticFileOptions(){
    ContentTypeProvider = provider,
});
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
