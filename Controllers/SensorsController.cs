using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenMonitor.Data;
using GardenMonitor.Models;


[ApiController]
[Route("api/[controller]")]
public class SensorsController : ControllerBase
{
private readonly GardenContext _db;
public SensorsController(GardenContext db) => _db = db;


[HttpGet]
public async Task<IActionResult> GetAll() => Ok(await _db.Sensors.ToListAsync());


[HttpGet("{id}")]
public async Task<IActionResult> Get(int id)
{
var s = await _db.Sensors.FindAsync(id);
if (s == null) return NotFound();
return Ok(s);
}


[HttpPost]
public async Task<IActionResult> Create(Sensor sensor)
{
_db.Sensors.Add(sensor);
await _db.SaveChangesAsync();
return CreatedAtAction(nameof(Get), new { id = sensor.Id }, sensor);
}


[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, Sensor updated)
{
var s = await _db.Sensors.FindAsync(id);
if (s == null) return NotFound();
s.Name = updated.Name;
s.Tipo = updated.Tipo;
s.Conexion = updated.Conexion;
s.Ubicacion = updated.Ubicacion;
s.Activo = updated.Activo;
await _db.SaveChangesAsync();
return NoContent();
}


[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
var s = await _db.Sensors.FindAsync(id);
if (s == null) return NotFound();
_db.Sensors.Remove(s);
await _db.SaveChangesAsync();
return NoContent();
}
}