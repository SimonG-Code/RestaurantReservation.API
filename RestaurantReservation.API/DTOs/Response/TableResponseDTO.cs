using RestaurantReservation.Domain.Enums;

namespace RestaurantReservation.API.DTOs.Response;

public class TableResponseDTO
{
    public int Id { get; set; }

    public int Number { get; set; }

    public int Capacity { get; set; }

    public TableStatus Status { get; set; }

    public int RestaurantId { get; set; }

    public DateTime CreatedAt { get; set; }
}