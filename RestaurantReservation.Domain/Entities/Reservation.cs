using RestaurantReservation.Domain.Enums;

namespace RestaurantReservation.Domain.Entities;

public class Reservation
{
    public int Id { get; set; }

    public DateTime ReservationDate { get; set; }

    public int NumberOfGuests { get; set; }

    public ReservationStatus Status { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public int TableId { get; set; }

    public Table Table { get; set; } = null!;

    public Order? Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}