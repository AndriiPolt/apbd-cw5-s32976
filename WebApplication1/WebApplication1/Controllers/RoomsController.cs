using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        IEnumerable<Room> rooms = Dane.Rooms;

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly == true)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = Dane.Rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
            return NotFound();

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var rooms = Dane.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public ActionResult<Room> Create(Room room)
    {
        if (string.IsNullOrWhiteSpace(room.Name) || string.IsNullOrWhiteSpace(room.BuildingCode))
            return BadRequest("Name i BuildingCode nie mogą być puste.");

        if (room.Capacity <= 0)
            return BadRequest("Capacity musi być większe od 0.");

        int newId = Dane.Rooms.Any()
            ? Dane.Rooms.Max(r => r.Id) + 1
            : 1;

        room.Id = newId;
        Dane.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Room> Update(int id, Room updatedRoom)
    {
        var existingRoom = Dane.Rooms.FirstOrDefault(r => r.Id == id);

        if (existingRoom == null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(updatedRoom.Name) || string.IsNullOrWhiteSpace(updatedRoom.BuildingCode))
            return BadRequest("Name i BuildingCode nie mogą być puste.");

        if (updatedRoom.Capacity <= 0)
            return BadRequest("Capacity musi być większe od 0.");

        existingRoom.Name = updatedRoom.Name;
        existingRoom.BuildingCode = updatedRoom.BuildingCode;
        existingRoom.Floor = updatedRoom.Floor;
        existingRoom.Capacity = updatedRoom.Capacity;
        existingRoom.HasProjector = updatedRoom.HasProjector;
        existingRoom.IsActive = updatedRoom.IsActive;

        return Ok(existingRoom);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = Dane.Rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
            return NotFound();

        bool hasReservations = Dane.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
            return Conflict("Nie można usunąć sali z powiązanymi rezerwacjami.");

        Dane.Rooms.Remove(room);
        return NoContent();
    }
}