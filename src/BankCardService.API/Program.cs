using BankCardService.API.Extensions;
using BankCardService.API.GlobalExceptionMiddleware;
using BankCardService.Application.Interfaces;
using BankCardService.Infrastructure.Data;
using BankCardService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<BankCardDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("BankCardDb")
    )
);

// Dependency Injection
builder.Services.AddScoped<IBankCardRepository, BankCardRepository>();
builder.Services.AddScoped<IBankCardService, BankCardService.Application.Services.BankCardService>();
builder.Services.AddHealthChecksConfiguration(builder.Configuration);


var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();



// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware pipeline
app.UseHttpsRedirection();

app.MapHealthCheckEndpoints();

app.MapControllers();

app.Run();
