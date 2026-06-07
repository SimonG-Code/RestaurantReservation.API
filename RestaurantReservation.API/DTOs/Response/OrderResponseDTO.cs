namespace RestaurantReservation.API.DTOs.Response
{
    public class OrderResponseDTO
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
