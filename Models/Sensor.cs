namespace GardenMonitor.Models;


public class Sensor
{
public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Tipo { get; set; } = string.Empty; 
public string Conexion { get; set; } = "wifi"; 
public string Ubicacion { get; set; } = string.Empty;
public bool Activo { get; set; } = true;
}