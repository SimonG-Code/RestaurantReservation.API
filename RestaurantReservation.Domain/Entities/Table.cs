using RestaurantReservation.Domain.Enums;

namespace RestaurantReservation.Domain.Entities;

public class Table
{
    public int Id { get; set; }

    public int Number { get; set; }

    public int Capacity { get; set; }

    public TableStatus Status { get; set; }

    public int RestaurantId { get; set; }

    public Restaurant Restaurant { get; set; } = null!;

    public ICollection<Reservation> Reservations { get; set; }
        = new List<Reservation>();

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}