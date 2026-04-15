using  WebApplication1.Models;
namespace WebApplication1.Data;

public class Dane
{
    public static List<Room> Rooms { get; } = new();
    public static List<Reservation> Reservations { get; } = new();

    private static bool _isSeeded = false;

    public static void Seed()
    {
        if (_isSeeded) return;

        Rooms.AddRange(new List<Room>
        {
            new Room { Id = 1, Name = "Sala A101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "Sala A202", BuildingCode = "A", Floor = 2, Capacity = 30, HasProjector = true, IsActive = true },
            new Room { Id = 3, Name = "Sala B105", BuildingCode = "B", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true },
            new Room { Id = 4, Name = "Lab C301", BuildingCode = "C", Floor = 3, Capacity = 24, HasProjector = true, IsActive = false },
            new Room { Id = 5, Name = "Sala B210", BuildingCode = "B", Floor = 2, Capacity = 40, HasProjector = true, IsActive = true }
        });

        Reservations.AddRange(new List<Reservation>
        {
            new Reservation
            {
                Id = 1,
                RoomId = 1,
                OrganizerName = "Anna Kowalska",
                Topic = "Podstawy REST",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                Status = "confirmed"
            },
            new Reservation
            {
                Id = 2,
                RoomId = 2,
                OrganizerName = "Jan Nowak",
                Topic = "Warsztaty z ASP.NET Core",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(12, 30),
                Status = "planned"
            },
            new Reservation
            {
                Id = 3,
                RoomId = 3,
                OrganizerName = "Katarzyna Zielińska",
                Topic = "HTTP w praktyce",
                Date = new DateOnly(2026, 5, 11),
                StartTime = new TimeOnly(8, 30),
                EndTime = new TimeOnly(10, 0),
                Status = "confirmed"
            },
            new Reservation
            {
                Id = 4,
                RoomId = 5,
                OrganizerName = "Piotr Wiśniewski",
                Topic = "Konsultacje projektowe",
                Date = new DateOnly(2026, 5, 12),
                StartTime = new TimeOnly(13, 0),
                EndTime = new TimeOnly(15, 0),
                Status = "cancelled"
            }
        });

        _isSeeded = true;
    }
}