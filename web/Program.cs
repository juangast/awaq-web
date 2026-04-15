using web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    var p = options.ModelBindingMessageProvider;
    p.SetValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
    p.SetAttemptedValueIsInvalidAccessor((value, field) => $"El valor '{value}' no es válido para {field}.");
    p.SetMissingBindRequiredValueAccessor(field => $"El campo {field} es requerido.");
    p.SetMissingKeyOrValueAccessor(() => "Se requiere un valor.");
    p.SetMissingRequestBodyRequiredValueAccessor(() => "Se requiere un cuerpo en la petición.");
    p.SetUnknownValueIsInvalidAccessor(field => $"El valor proporcionado para {field} no es válido.");
    p.SetValueMustBeANumberAccessor(field => $"El campo {field} debe ser un número.");
    p.SetValueMustNotBeNullAccessor(value => $"El valor '{value}' no es válido.");
    p.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
    p.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor proporcionado no es válido.");
    p.SetNonPropertyValueMustBeANumberAccessor(() => "El valor debe ser un número.");
});
builder.Services.AddScoped<IUserProgressService, HttpUserProgressService>();
builder.Services.AddHttpClient<IUserProgressService, HttpUserProgressService>();


builder.Services.AddHttpClient<ITiendaService, TiendaService>(client =>
{
    client.BaseAddress = new Uri("https://10.22.165.215:2367/");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

builder.Services.AddHttpClient<IPostulantService, PostulantService>(client =>
{
    client.BaseAddress = new Uri("https://10.22.154.70:5050/");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

builder.Services.AddHttpClient<IRegistrarUsuariosService, RegistrarUsuariosService>(client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:5050/");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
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

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
