using System.Net;
using DriveNow.Models;

namespace DriveNow.Services;

public class LocationService(HttpClient httpClient)
{
    private readonly ApiClient api = new(httpClient);

    public Task<List<Location>> GetLocationsAsync() =>
        api.GetAsync<List<Location>>("locations");

    public async Task<Location> GetLocationByIdAsync(int id)
    {
        try
        {
            return await api.GetAsync<Location>($"locations/{id}");
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Use the list when the individual endpoint returns 404.
            var locations = await GetLocationsAsync();

            return locations.FirstOrDefault(location => location.Id == id)
                ?? throw new ApiException(
                    "The selected location could not be found.",
                    HttpStatusCode.NotFound);
        }
    }
}
