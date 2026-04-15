using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> reservations = Dane.Reservations;

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = Dane.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create(Reservation reservation)
    {
        if (reservation.RoomId <= 0)
            return BadRequest("RoomId musi być większe od 0.");

        if (string.IsNullOrWhiteSpace(reservation.OrganizerName) || string.IsNullOrWhiteSpace(reservation.Topic))
            return BadRequest("OrganizerName i Topic nie mogą być puste.");

        if (string.IsNullOrWhiteSpace(reservation.Status))
            return BadRequest("Status nie może być pusty.");

        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest("EndTime musi być późniejsze niż StartTime.");

        var room = Dane.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return BadRequest("Sala nie istnieje.");

        if (!room.IsActive)
            return BadRequest("Nie można dodać rezerwacji do nieaktywnej sali.");

        bool conflictExists = Dane.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime);

        if (conflictExists)
            return Conflict("Rezerwacja koliduje z istniejącą rezerwacją.");

        int newId = Dane.Reservations.Any()
            ? Dane.Reservations.Max(r => r.Id) + 1
            : 1;

        reservation.Id = newId;
        Dane.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update(int id, Reservation updatedReservation)
    {
        var existingReservation = Dane.Reservations.FirstOrDefault(r => r.Id == id);

        if (existingReservation == null)
            return NotFound();

        if (updatedReservation.RoomId <= 0)
            return BadRequest("RoomId musi być większe od 0.");

        if (string.IsNullOrWhiteSpace(updatedReservation.OrganizerName) || string.IsNullOrWhiteSpace(updatedReservation.Topic))
            return BadRequest("OrganizerName i Topic nie mogą być puste.");

        if (string.IsNullOrWhiteSpace(updatedReservation.Status))
            return BadRequest("Status nie może być pusty.");

        if (updatedReservation.EndTime <= updatedReservation.StartTime)
            return BadRequest("EndTime musi być późniejsze niż StartTime.");

        var room = Dane.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room == null)
            return BadRequest("Sala nie istnieje.");

        if (!room.IsActive)
            return BadRequest("Nie można przypisać rezerwacji do nieaktywnej sali.");

        bool conflictExists = Dane.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date == updatedReservation.Date &&
            updatedReservation.StartTime < r.EndTime &&
            updatedReservation.EndTime > r.StartTime);

        if (conflictExists)
            return Conflict("Rezerwacja koliduje z istniejącą rezerwacją.");

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName;
        existingReservation.Topic = updatedReservation.Topic;
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status;

        return Ok(existingReservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = Dane.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        Dane.Reservations.Remove(reservation);
        return NoContent();
    }
}