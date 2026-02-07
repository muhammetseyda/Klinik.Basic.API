using Carter;
using FluentValidation;
using Klinik.Basic.API.Features.Clinic.CreateClinic;
using Klinik.Basic.API.Infarastructure.Persistence.Context;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbcontext>(opt => opt.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));

var config = CreateClinicMapping.Register();
builder.Services.AddSingleton(config);
builder.Services.AddMapster();

builder.Services.AddValidatorsFromAssemblyContaining<CreateClinicValidator>();

builder.Services.AddCarter();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(sc =>
    {
        sc.Theme = ScalarTheme.DeepSpace;
        sc.Title = "Your Api Title Enes";
        sc.Layout = ScalarLayout.Modern;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapCarter();
app.Run();
