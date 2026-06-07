namespace RestaurantReservation.API.DTOs.Request;

public class TableRequestDTO
{
    public int Number { get; set; }

    public int Capacity { get; set; }

    public int RestaurantId { get; set; }
}