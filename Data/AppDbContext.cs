
namespace GardenMonitor.Data;
using Microsoft.EntityFrameworkCore;
using GardenMonitor.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SensorData> SensorDatos => Set<SensorData>();
    public DbSet<IrrigationSchedule> Riegos => Set<IrrigationSchedule>();
}
