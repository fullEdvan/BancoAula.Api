using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<BancoContext>(opcoes =>
    opcoes.UseSqlServer(
        builder.Configuration.GetConnectionString("Padrao")));

var app = builder.Build();

app.MapControllers();

app.Run();
