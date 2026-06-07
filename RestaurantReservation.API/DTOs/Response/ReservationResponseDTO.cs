using RestaurantReservation.Domain.Enums;

namespace RestaurantReservation.API.DTOs.Response;

public class ReservationResponseDTO
{
    public int Id { get; set; }

    public DateTime ReservationDate { get; set; }

    public int NumberOfGuests { get; set; }
    public ReservationStatus Status { get; set; }
    public int CustomerId { get; set; }

    public int TableId { get; set; }

    public DateTime CreatedAt { get; set; }
}