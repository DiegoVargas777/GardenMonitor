using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenMonitor.Data;
using GardenMonitor.Models;
using Microsoft.AspNetCore.SignalR;
using GardenMonitor.Hubs;


[ApiController]
[Route("api/[controller]")]
public class ReadingsController : ControllerBase
{
    private readonly GardenContext _db;
    private readonly IHubContext<RealTimeHub> _hub;


    public ReadingsController(GardenContext db, IHubContext<RealTimeHub> hub)
    {
        _db = db;
        _hub = hub;
    }


    [HttpPost]
    public async Task<IActionResult> Create(SensorReading reading)
    {
        reading.Timestamp = reading.Timestamp == default ? DateTime.UtcNow : reading.Timestamp;
        _db.SensorReadings.Add(reading);
        await _db.SaveChangesAsync();


        // enviar por SignalR a clientes
        await _hub.Clients.All.SendAsync("ReceiveReading", new
        {
            reading.Id,
            reading.SensorId,
            reading.TemperaturaC,
            reading.HumedadRelativa,
            reading.Timestamp
        });


        return Ok(reading);
    }
}