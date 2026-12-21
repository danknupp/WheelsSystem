using Microsoft.EntityFrameworkCore;
using WheelsSystem.Data;
using WheelsSystem.Models;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Adicionando o banco de dados
builder.Services.AddDbContext<BicicletaDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adicionando o sistema de aluguel
builder.Services.AddScoped<SistemaAluguel>();

var app = builder.Build();

// Seed inicial de dados
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BicicletaDbContext>();

    context.Database.Migrate();

    if (!context.Bicicletas.Any())
    {
        context.Bicicletas.AddRange(
            new Bicicleta
            {
                Modelo = "Mountain Bike",
                PrecoDiaria = 25.00m,
                Status = StatusBicicleta.Disponivel,
                ImagemUri = "/images/mountain_bike.png",
                Descricao = "Ideal para trilhas e percursos urbanos."
            },
            new Bicicleta
            {
                Modelo = "Bicicleta Urbana",
                PrecoDiaria = 18.50m,
                Status = StatusBicicleta.Disponivel,
                ImagemUri = "/images/urban_bike.png",
                Descricao = "Perfeita para deslocamentos no dia a dia."
            },
            new Bicicleta
            {
                Modelo = "Speed Bike",
                PrecoDiaria = 30.00m,
                Status = StatusBicicleta.Disponivel,
                ImagemUri = "/images/speed_bike.png",
                Descricao = "Leve e rápida para longas distâncias."
            }
        );

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
