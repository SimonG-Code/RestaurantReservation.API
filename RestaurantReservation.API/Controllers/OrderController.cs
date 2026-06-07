using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.DTOs.Request;
using RestaurantReservation.API.DTOs.Response;
using RestaurantReservation.DataAccess.Context;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Domain.Enums;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public OrderController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponseDTO>> Create(
        OrderRequestDTO request)
    {
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == request.ReservationId);

        if (reservation == null)
            return BadRequest("Reservation not found");

        var existingOrder = await _context.Orders
            .FirstOrDefaultAsync(o => o.ReservationId == request.ReservationId);

        if (existingOrder != null)
            return BadRequest("Reservation already has an order");

        var order = new Order
        {
            ReservationId = reservation.Id,
            TotalAmount = 0,
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        return Ok(new OrderResponseDTO
        {
            Id = order.Id,
            ReservationId = order.ReservationId,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderResponseDTO>>> GetAll()
    {
        var orders = await _context.Orders
            .Select(o => new OrderResponseDTO
            {
                Id = o.Id,
                ReservationId = o.ReservationId,
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderResponseDTO>> GetById(int id)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound();

        return Ok(new OrderResponseDTO
        {
            Id = order.Id,
            ReservationId = order.ReservationId,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt
        });
    }
}