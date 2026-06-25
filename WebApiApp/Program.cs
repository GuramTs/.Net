using Data;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using Services.Abstract;
using Services.Impl;

var builder = WebApplication.CreateBuilder(args);

// ---- PHASE 1: register services into the DI container ----
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("InventoryDb"));

builder.Services.AddScoped<IInventoryService, InventoryService>();

var app = builder.Build();

// ---- seed the in-memory database ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

// ---- PHASE 2: middleware pipeline ----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();