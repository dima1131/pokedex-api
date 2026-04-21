using Pokedex.Api.Endpoints;
using Pokedex.Core.Services;
using Pokedex.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<PokemonService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapGet("/health", () => Results.Ok("ok")).WithName("Health");
app.MapPokemonEndpoints();

app.Run();

public partial class Program;
