using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using Seguro.Data;
using Seguro.infra;
using System.Net.Mail;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//var serverVersion = new MariaDbServerVersion(new Version(11, 5, 2));
//var serverVersion = new MySqlServerVersion(new Version(8, 0, 28));
//var serverVersion = ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"));
/*
builder.Services.AddDbContext<SeguradoraDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"), serverVersion)
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors()
    );
*/

builder.Services.AddDbContextPool<SeguradoraDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//PARA IGNORAR O LOOP no Mapeamqnto de Classes (relacionamentos)
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = true;
});

//PARA ENVIO DE EMAIL
builder.Services
    .AddFluentEmail("eqvygm0x6ejl0p7w@mailersend.com") // O remetente padrão
    .AddSmtpSender("smtp.mailersend.net", 587, "MS_WpxFBm@test-nrw7gymkqzrg2k8e.mlsender.net", "mssp.oDc3A0i.k68zxl2wqk9lj905.hXgQo1G"); // Servidor SMTP, porta e SSL // Ajuste para o seu provedor de e-mail


builder.Services.AddScoped<MailService>();
builder.Services.AddTransient<MailService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(C =>
{
    C.SwaggerDoc("v1", new OpenApiInfo { Title = "Seguradora", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Seguradora"));

    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseCors(
    x => x
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
