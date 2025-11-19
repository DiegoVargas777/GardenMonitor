using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenMonitor.Data;
using GardenMonitor.Models;

[ApiController]
[Route("api/[controller]")]
public class SchedulesController : ControllerBase
{
private readonly GardenContext _db;
public SchedulesController(GardenContext db) => _db = db;


[HttpGet]
public async Task<IActionResult> GetAll() => Ok(await _db.IrrigationSchedules.ToListAsync());


[HttpPost]
public async Task<IActionResult> Create(IrrigationSchedule schedule)
{
_db.IrrigationSchedules.Add(schedule);
await _db.SaveChangesAsync();
return CreatedAtAction(nameof(GetAll), new { id = schedule.Id }, schedule);
}


[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, IrrigationSchedule updated)
{
var s = await _db.IrrigationSchedules.FindAsync(id);
if (s == null) return NotFound();
s.Nombre = updated.Nombre;
s.DiasSemana = updated.DiasSemana;
s.Hora = updated.Hora;
s.DuracionSegundos = updated.DuracionSegundos;
s.Activo = updated.Activo;
await _db.SaveChangesAsync();
return NoContent();
}


[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
var s = await _db.IrrigationSchedules.FindAsync(id);
if (s == null) return NotFound();
_db.IrrigationSchedules.Remove(s);
await _db.SaveChangesAsync();
return NoContent();
}
}