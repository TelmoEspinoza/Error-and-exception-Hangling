using Microsoft.EntityFrameworkCore;
using sample23.Data;
using sample23.Infrastructure;
using sample23.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<Sample23DbContext>(con => con.UseSqlServer(builder.Configuration.GetConnectionString("ConSample23")));
builder.Services.AddCors(cor => { cor.AddPolicy("cors23", policy => { policy.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200"); }); });
builder.Services.AddScoped<IOrderServices, OrderService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("cors23");
app.UseAuthorization();
app.MapScalarApiReference();
app.MapControllers();

app.Run();
