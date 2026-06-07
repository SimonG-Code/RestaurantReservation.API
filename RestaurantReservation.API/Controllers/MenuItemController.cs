using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.DTOs.Request;
using RestaurantReservation.API.DTOs.Response;
using RestaurantReservation.DataAccess.Context;
using RestaurantReservation.Domain.Entities;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuItemController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public MenuItemController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<MenuItemResponseDTO>> Create(
        MenuItemRequestDTO request)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId);

        if (restaurant == null)
            return BadRequest("Restaurant not found");

        var menuItem = new MenuItem
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            RestaurantId = request.RestaurantId,
            CreatedAt = DateTime.UtcNow
        };

        _context.MenuItems.Add(menuItem);

        await _context.SaveChangesAsync();

        return Ok(new MenuItemResponseDTO
        {
            Id = menuItem.Id,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            RestaurantId = menuItem.RestaurantId,
            CreatedAt = menuItem.CreatedAt
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuItemResponseDTO>>> GetAll()
    {
        var menuItems = await _context.MenuItems
            .Select(m => new MenuItemResponseDTO
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                RestaurantId = m.RestaurantId,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync();

        return Ok(menuItems);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MenuItemResponseDTO>> GetById(int id)
    {
        var menuItem = await _context.MenuItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null)
            return NotFound();

        return Ok(new MenuItemResponseDTO
        {
            Id = menuItem.Id,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            RestaurantId = menuItem.RestaurantId,
            CreatedAt = menuItem.CreatedAt
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        MenuItemRequestDTO request)
    {
        var menuItem = await _context.MenuItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null)
            return NotFound();

        menuItem.Name = request.Name;
        menuItem.Description = request.Description;
        menuItem.Price = request.Price;
        menuItem.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok("Menu item updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var menuItem = await _context.MenuItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null)
            return NotFound("Menu item not found");

        _context.MenuItems.Remove(menuItem);

        await _context.SaveChangesAsync();

        return Ok("Menu item deleted successfully");
    }
}