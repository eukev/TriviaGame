using Trivia.Services;

var builder = WebApplication.CreateBuilder(args);
// Agregar servicios a la inyección de dependencias
builder.Services.AddHttpClient();  // Agregar esta línea para registrar HttpClient

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddControllersWithViews();


builder.Services.AddSingleton<EmailService>();
// Configurar la sesión
builder.Services.AddDistributedMemoryCache(); // Necesario para almacenar los datos de sesión en memoria
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Establecer el tiempo de expiración de la sesión
    options.Cookie.HttpOnly = true; // Hace que la cookie sea accesible solo por el servidor
    options.Cookie.IsEssential = true; // Indica que la cookie es esencial para la aplicación
});
// Configuración de CORS (si necesitas que se realicen solicitudes desde otros dominios)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
// Configurar el servicio de autenticación si usas Identity
builder.Services.AddAuthentication()
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/VLogin"; // Establecer la ruta de inicio de sesión
    });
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

// Configurar el middleware de la aplicación.
app.UseCors("AllowAll");
app.UseSession(); // Habilitar el middleware de sesión
app.UseRouting();

app.UseAuthentication(); // Si usas autenticación basada en Identity
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=VLogin}/{id?}");
app.MapControllers();  // Asegura que las rutas de la API sean manejadas
app.Run();


