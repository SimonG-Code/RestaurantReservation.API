namespace RestaurantReservation.API.DTOs.Request
{
    public class OrderItemRequestDTO
    {
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
    }
}
