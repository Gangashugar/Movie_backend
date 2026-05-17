using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

using Movie_API.Data;
using Movie_API.Models;
using Movie_API.DTOs;

namespace Movie_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(
            BookingRequestDto request)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                decimal total = 0;

                foreach (var seat in request.Seats)
                {
                    bool alreadyBooked =
                        await _context.TicketDetails.AnyAsync(x =>

                            x.ShowtimeId == request.ShowtimeId &&

                            x.RowNumber == seat.RowNumber &&

                            x.SeatNumber == seat.SeatNumber);

                    if (alreadyBooked)
                    {
                        throw new Exception(
                            $"Seat {seat.RowNumber}{seat.SeatNumber} already reserved");
                    }

                    if (seat.RowNumber == "G" ||
                        seat.RowNumber == "H")
                    {
                        total += 350;
                    }
                    else
                    {
                        total += 200;
                    }
                }

                var booking = new Booking
                {
                    UserId = request.UserId,

                    ShowtimeId = request.ShowtimeId,

                    BookingReference =
                        Guid.NewGuid().ToString(),

                    TotalAmount = total,

                    BookingTime = DateTime.Now
                };

                _context.Bookings.Add(booking);

                await _context.SaveChangesAsync();

                foreach (var seat in request.Seats)
                {
                    var ticket = new TicketDetail
                    {
                        BookingId = booking.BookingId,

                        ShowtimeId = request.ShowtimeId,

                        RowNumber = seat.RowNumber,

                        SeatNumber = seat.SeatNumber,

                        Price =
                            seat.RowNumber == "G" ||
                            seat.RowNumber == "H"
                            ? 350
                            : 200
                    };

                    _context.TicketDetails.Add(ticket);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Booking Successful",

                    bookingReference =
                        booking.BookingReference
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}