var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

// Configure database (Infrastructure)
builder.Services.AddScoped<IServiceCollection>(sp => builder.Services);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapHealthChecks("/health");

// Map endpoints
app.MapGet("/", () => "Clean Architecture API - Ready for features!")
   .WithName("RootEndpoint")
   .WithOpenApi();

app.Run();
