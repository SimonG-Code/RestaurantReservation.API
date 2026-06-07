namespace RestaurantReservation.API.DTOs.Request;

public class ReservationRequestDTO
{
    public DateTime ReservationDate { get; set; }

    public int NumberOfGuests { get; set; }

    public int CustomerId { get; set; }

    public int TableId { get; set; }
}