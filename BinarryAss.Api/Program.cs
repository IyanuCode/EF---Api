using BinarryAss.EntityFramwork;             // For FamilyDbContext
using BinarryAss.EntityFramwork.Repository;  // For FamilyClass & IFamily
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------------- DbContext -----------------
builder.Services.AddDbContext<FamilyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------- Repository / Service -----------------
// Inject IFamily implementation (your CRUD class)
builder.Services.AddScoped<IFamily, FamilyCrud>();

// Inject FamilyClass (the wrapper/service)
builder.Services.AddScoped<FamilyClass>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Map controllers
app.MapControllers();

app.Run();
