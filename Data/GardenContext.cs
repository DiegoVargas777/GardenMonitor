using Microsoft.EntityFrameworkCore;
using GardenMonitor.Models;


namespace GardenMonitor.Data;

public class GardenContext : DbContext
{
    public GardenContext(DbContextOptions<GardenContext> options) : base(options) { }


    public DbSet<Sensor> Sensors { get; set; } = null!;
    public DbSet<SensorReading> SensorReadings { get; set; } = null!;
    public DbSet<IrrigationSchedule> IrrigationSchedules { get; set; } = null!;



}