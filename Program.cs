using Microsoft.EntityFrameworkCore;
using GardenMonitor.Models;
using GardenMonitor.Data;

var connectionString = "server=localhost;database=gardenmonitor;user=root;password=TuPassword;";
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GardenContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/", () => "Hello World!");
app.Run();
