using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.DTOs.Request;
using RestaurantReservation.API.DTOs.Response;
using RestaurantReservation.DataAccess.Context;
using RestaurantReservation.Domain.Entities;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderItemController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public OrderItemController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<OrderItemResponseDTO>> Create(
        OrderItemRequestDTO request)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId);

        if (order == null)
            return BadRequest("Order not found");

        var menuItem = await _context.MenuItems
            .FirstOrDefaultAsync(m => m.Id == request.MenuItemId);

        if (menuItem == null)
            return BadRequest("Menu item not found");

        decimal subTotal = menuItem.Price * request.Quantity;

        var orderItem = new OrderItem
        {
            OrderId = request.OrderId,
            MenuItemId = request.MenuItemId,
            Quantity = request.Quantity,
            UnitPrice = menuItem.Price,
            SubTotal = subTotal
        };

        _context.OrderItems.Add(orderItem);

        order.TotalAmount += subTotal;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new OrderItemResponseDTO
        {
            Id = orderItem.Id,
            OrderId = orderItem.OrderId,
            MenuItemId = orderItem.MenuItemId,
            Quantity = orderItem.Quantity,
            UnitPrice = orderItem.UnitPrice,
            SubTotal = orderItem.SubTotal
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderItemResponseDTO>>> GetAll()
    {
        var items = await _context.OrderItems
            .Select(i => new OrderItemResponseDTO
            {
                Id = i.Id,
                OrderId = i.OrderId,
                MenuItemId = i.MenuItemId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                SubTotal = i.SubTotal
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderItemResponseDTO>> GetById(int id)
    {
        var item = await _context.OrderItems
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item == null)
            return NotFound();

        return Ok(new OrderItemResponseDTO
        {
            Id = item.Id,
            OrderId = item.OrderId,
            MenuItemId = item.MenuItemId,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            SubTotal = item.SubTotal
        });
    }
}