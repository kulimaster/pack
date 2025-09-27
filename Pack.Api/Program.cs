using Pack.Application;
using Pack.Infrastructure;
using Pack.Shared;

var builder = WebApplication.CreateBuilder(args);
// Získání IConfiguration
var configuration = builder.Configuration;

// Add services to the container.
builder.Services.AddInfrastructure(configuration);
builder.Services.AddShared();
builder.Services.AddApplication();
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
}

app.UseShared();

app.UseRouting();

app.MapControllers(); 

app.Run();