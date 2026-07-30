using HabitTracker.Api.Data;
using Microsoft.EntityFrameworkCore;
using HabitTracker.Api.Repositories;
using HabitTracker.Api.Mapping;
using AutoMapper;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IHabitRepository, HabitRepository>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<HabitProfile>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();