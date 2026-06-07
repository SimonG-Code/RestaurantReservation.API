namespace RestaurantReservation.API.DTOs.Response;
public class RestaurantResponseDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}