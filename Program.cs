using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ApplicacionWeb_Bran.Data;
var builder = WebApplication.CreateBuilder(args);

// Agregar Razor Pages
builder.Services.AddRazorPages();
builder.Services.AddDbContext<ApplicacionWeb_BranContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicacionWeb_BranContext") ?? throw new InvalidOperationException("Connection string 'ApplicacionWeb_BranContext' not found.")));

var app = builder.Build();

// Configuración de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Importante para CSS, JS e imágenes
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Mapear Razor Pages
app.MapRazorPages();

app.Run();