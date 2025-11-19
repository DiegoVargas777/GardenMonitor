namespace GardenMonitor.Models;
public class IrrigationSchedule
{
public int Id { get; set; }
public string Nombre { get; set; } = string.Empty;
// Guardamos días como JSON o CSV; para simplicidad: CSV "Mon,Tue,Wed"
public string DiasSemana { get; set; } = string.Empty;
public TimeSpan Hora { get; set; }
public int DuracionSegundos { get; set; } = 0;
public bool Activo { get; set; } = true;
}
