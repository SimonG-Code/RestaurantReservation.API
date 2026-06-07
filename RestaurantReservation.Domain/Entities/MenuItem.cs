using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantReservation.Domain.Entities;
public class MenuItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int RestaurantId { get; set; }

    public Restaurant Restaurant { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}