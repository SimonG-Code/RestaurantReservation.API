using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.DTOs.Request;
using RestaurantReservation.API.DTOs.Response;
using RestaurantReservation.DataAccess.Context;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Domain.Enums;

namespace RestaurantReservation.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TableController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public TableController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<TableResponseDTO>> Create(
        TableRequestDTO request)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId);

        if (restaurant == null)
        {
            return BadRequest("Restaurant not found");
        }

        var table = new Table
        {
            Number = request.Number,
            Capacity = request.Capacity,
            RestaurantId = request.RestaurantId,
            Status = TableStatus.Available,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tables.Add(table);

        await _context.SaveChangesAsync();

        return Ok(new TableResponseDTO
        {
            Id = table.Id,
            Number = table.Number,
            Capacity = table.Capacity,
            Status = table.Status,
            RestaurantId = table.RestaurantId,
            CreatedAt = table.CreatedAt
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TableResponseDTO>>> GetAll()
    {
        var tables = await _context.Tables
            .Select(t => new TableResponseDTO
            {
                Id = t.Id,
                Number = t.Number,
                Capacity = t.Capacity,
                Status = t.Status,
                RestaurantId = t.RestaurantId,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return Ok(tables);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var table = await _context.Tables
            .FirstOrDefaultAsync(t => t.Id == id);

        if (table == null)
            return NotFound("Table not found");

        _context.Tables.Remove(table);

        await _context.SaveChangesAsync();

        return Ok("Table deleted successfully");
    }
}