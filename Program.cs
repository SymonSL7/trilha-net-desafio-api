using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using trilha_net_desafio_api.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrganizadorContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("ConexaoPadrao"),
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("ConexaoPadrao"))));

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
