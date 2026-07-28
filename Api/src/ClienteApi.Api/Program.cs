using ClienteApi.Api.Extensions;
using ClienteApi.Api.Middlewares;
using ClienteApi.Application;
using ClienteApi.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configuração de Logging
builder.Host.AddSerilogLogging();

// Registro de Serviços
builder.Services.AddControllers();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddSwaggerDocumentation();
builder.Services.AddHealthCheckConfiguration();

var app = builder.Build();

// Inicialização do Banco de Dados
app.EnsureDatabaseCreated();

// Pipeline HTTP e Middlewares
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseSerilogRequestLogging();
app.UseSwaggerDocumentation();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.UseHealthCheckEndpoints();

app.Run();
