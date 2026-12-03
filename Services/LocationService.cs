using DriveNow.Models;

namespace DriveNow.Services;

public class LocationService(HttpClient httpClient)
{
    private readonly ApiClient api = new(httpClient);

    public Task<List<Location>> GetLocationsAsync() =>
        api.GetAsync<List<Location>>("locations");

    public Task<Location> GetLocationByIdAsync(int id) =>
        api.GetAsync<Location>($"locations/{id}");
}
