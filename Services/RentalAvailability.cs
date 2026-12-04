using DriveNow.Models;

namespace DriveNow.Services;

public static class RentalAvailability
{
    public static bool IsAvailable(Car car, IEnumerable<Booking> bookings, DateTime date)
    {
        var day = date.Date;

        return car.Available && !bookings.Any(booking =>
            booking.CarId == car.Id &&
            booking.StartDate.Date <= day &&
            day < booking.EndDate.Date);
    }
}
