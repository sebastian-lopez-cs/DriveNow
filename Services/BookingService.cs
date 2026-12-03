using DriveNow.Models;

namespace DriveNow.Services;

public class BookingService(HttpClient httpClient)
{
    private readonly ApiClient api = new(httpClient);

    public Task<List<Booking>> GetBookingsAsync() =>
        api.GetAsync<List<Booking>>("bookings");

    public Task<Booking> GetBookingByIdAsync(int id) =>
        api.GetAsync<Booking>($"bookings/{id}");

    public Task CreateBookingAsync(Booking booking) =>
        api.SendJsonAsync(HttpMethod.Post, "bookings", booking);

    public Task DeleteBookingAsync(int id) =>
        api.DeleteAsync($"bookings/{id}");
}
