namespace RestaurantReservation.API.DTOs.Request;

public class UpdateReservationRequestDTO
{
    public DateTime ReservationDate { get; set; }

    public int NumberOfGuests { get; set; }

    public int TableId { get; set; }
}