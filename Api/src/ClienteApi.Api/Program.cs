using ClienteApi.Api.Middlewares;
using ClienteApi.Application;
using ClienteApi.Infrastructure;
using ClienteApi.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serviços do Container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Registrar Camadas Application e Infrastructure
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Garantir a Criação do Banco de Dados SQLite no Startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

// Middleware de Exceção Global (RFC 7807 - Problem Details)
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configurar Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
