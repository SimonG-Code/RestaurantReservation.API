using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantReservation.Domain.Entities;

public class Customer
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Reservation> Reservations { get; set; }
        = new List<Reservation>();
}