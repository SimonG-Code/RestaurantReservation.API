using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.API.DTOs.Request;
using RestaurantReservation.API.DTOs.Response;
using RestaurantReservation.DataAccess.Context;
using RestaurantReservation.Domain.Entities;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantController : ControllerBase
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public RestaurantController(
        RestaurantDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET ALL
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RestaurantResponseDTO>>> GetAll()
    {
        var restaurants = await _context.Restaurants.ToListAsync();

        return Ok(
            _mapper.Map<List<RestaurantResponseDTO>>(restaurants));
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<ActionResult<RestaurantResponseDTO>> GetById(int id)
    {
        var restaurant =
            await _context.Restaurants.FindAsync(id);

        if (restaurant == null)
            return NotFound();

        return Ok(
            _mapper.Map<RestaurantResponseDTO>(restaurant));
    }

    // CREATE
    [HttpPost]
    public async Task<ActionResult<RestaurantResponseDTO>> Create(
        RestaurantRequestDTO dto)
    {
        var restaurant =
            _mapper.Map<Restaurant>(dto);

        restaurant.CreatedAt = DateTime.UtcNow;

        _context.Restaurants.Add(restaurant);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = restaurant.Id },
            _mapper.Map<RestaurantResponseDTO>(restaurant));
    }
}