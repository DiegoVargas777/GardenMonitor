namespace GardenMonitor.Models;


public class SensorReading
{
public int Id { get; set; }
public int SensorId { get; set; }
public Sensor? Sensor { get; set; }
public decimal TemperaturaC { get; set; }
public decimal HumedadRelativa { get; set; }
public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}