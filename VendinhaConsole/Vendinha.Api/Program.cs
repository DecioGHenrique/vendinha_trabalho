using Microsoft.EntityFrameworkCore;
using Vendinha.Contexts;
using Vendinha.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<DividaService>();

builder.Services.AddDbContext<VendinhaDbContext>(d => d.UseSqlite(VendinhaDbContext.ConnectionString));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<VendinhaDbContext>().CriarBanco();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
