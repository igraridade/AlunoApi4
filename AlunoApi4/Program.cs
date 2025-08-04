using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AlunoApi4.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AlunoApi4Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AlunoApi4Context") ?? throw new InvalidOperationException("Connection string 'AlunoApi4Context' not found.")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", Igraridade =>
    {
        Igraridade.AllowAnyOrigin();
        Igraridade.AllowAnyMethod();
        Igraridade.AllowAnyHeader();
    });
});





var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("PolicyIgraridade");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
