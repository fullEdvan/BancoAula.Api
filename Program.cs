using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;
using BancoAula.Api.Repositories;
using BancoAula.Api.Services;
using BancoAula.Api.Middleware;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 1. Registra o gerador do Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => 
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

builder.Services.AddDbContext<BancoContext>(opcoes =>
    opcoes.UseSqlServer(
        builder.Configuration.GetConnectionString("Padrao")));

// Registro das camadas na Injeção de Dependência
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IContaService, ContaService>();

var app = builder.Build();

app.UseMiddleware<ErroMiddleware>();

// 2. Ativa a interface visual do Swagger em desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
