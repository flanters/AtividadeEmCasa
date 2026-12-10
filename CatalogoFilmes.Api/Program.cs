using CatalogoFilmes.Application.Services;
using CatalogoFilmes.Domain.Repositories;
using CatalogoFilmes.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IFilmeRepository, InMemoryFilmeRepository>();
builder.Services.AddScoped<FilmeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
