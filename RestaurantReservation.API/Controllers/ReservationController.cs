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
public class ReservationController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public ReservationController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ReservationResponseDTO>> Create(
        ReservationRequestDTO request)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId);

        if (customer == null)
            return BadRequest("Customer not found");

        var table = await _context.Tables
            .FirstOrDefaultAsync(t => t.Id == request.TableId);

        if (table == null)
            return BadRequest("Table not found");

        if (request.NumberOfGuests > table.Capacity)
            return BadRequest(
                $"Table capacity is {table.Capacity}");

        if (table.Status != TableStatus.Available)
            return BadRequest(
                "Table is not available");

        var reservation = new Reservation
        {
            ReservationDate = request.ReservationDate,
            NumberOfGuests = request.NumberOfGuests,
            CustomerId = request.CustomerId,
            TableId = request.TableId,
            Status = ReservationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        table.Status = TableStatus.Reserved;

        _context.Reservations.Add(reservation);

        await _context.SaveChangesAsync();

        return Ok(new ReservationResponseDTO
        {
            Id = reservation.Id,
            ReservationDate = reservation.ReservationDate,
            NumberOfGuests = reservation.NumberOfGuests,
            Status = reservation.Status,
            CustomerId = reservation.CustomerId,
            TableId = reservation.TableId,
            CreatedAt = reservation.CreatedAt
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationResponseDTO>>> GetAll()
    {
        var reservations = await _context.Reservations
            .Select(r => new ReservationResponseDTO
            {
                Id = r.Id,
                ReservationDate = r.ReservationDate,
                NumberOfGuests = r.NumberOfGuests,
                Status = r.Status,
                CustomerId = r.CustomerId,
                TableId = r.TableId,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(reservations);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation == null)
            return NotFound("Reservation not found");

        var table = await _context.Tables
            .FirstOrDefaultAsync(t => t.Id == reservation.TableId);

        if (table != null)
        {
            table.Status = TableStatus.Available;
            table.UpdatedAt = DateTime.UtcNow;
        }

        reservation.Status = ReservationStatus.Cancelled;
        reservation.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok("Reservation cancelled successfully");
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
    int id,
    UpdateReservationRequestDTO request)
    {
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation == null)
            return NotFound("Reservation not found");

        // Date
        if (request.ReservationDate < DateTime.UtcNow)
            return BadRequest("Reservation date cannot be in the past");

        var newTable = await _context.Tables
            .FirstOrDefaultAsync(t => t.Id == request.TableId);

        if (newTable == null)
            return BadRequest("Table not found");

        // Capacity
        if (request.NumberOfGuests > newTable.Capacity)
            return BadRequest("Table capacity exceeded");

        // Change of table
        if (reservation.TableId != request.TableId)
        {
            var oldTable = await _context.Tables
                .FirstOrDefaultAsync(t => t.Id == reservation.TableId);

            if (newTable.Status != TableStatus.Available)
                return BadRequest("New table is not available");

            if (oldTable != null)
            {
                oldTable.Status = TableStatus.Available;
                oldTable.UpdatedAt = DateTime.UtcNow;
            }

            newTable.Status = TableStatus.Reserved;
            newTable.UpdatedAt = DateTime.UtcNow;
        }

        reservation.ReservationDate = request.ReservationDate;
        reservation.NumberOfGuests = request.NumberOfGuests;
        reservation.TableId = request.TableId;
        reservation.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok("Reservation updated successfully");
    }
    [HttpPatch("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        var reservation = await _context.Reservations
    .Where(r => r.Status != ReservationStatus.Cancelled)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation == null)
            return NotFound("Reservation not found");

        reservation.Status = ReservationStatus.Confirmed;
        reservation.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok("Reservation confirmed");
    }
}