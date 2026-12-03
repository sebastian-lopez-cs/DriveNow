using DriveNow.Models;

namespace DriveNow.Services;

public class CarService(HttpClient httpClient)
{
    private readonly ApiClient api = new(httpClient);

    public Task<List<Car>> GetCarsAsync() =>
        api.GetAsync<List<Car>>("cars");

    public Task<Car> GetCarByIdAsync(int id) =>
        api.GetAsync<Car>($"cars/{id}");

    public Task CreateCarAsync(Car car) =>
        api.SendJsonAsync(HttpMethod.Post, "cars", car);

    public Task UpdateCarAsync(Car car) =>
        api.SendJsonAsync(HttpMethod.Put, $"cars/{car.Id}", car);

    public Task DeleteCarAsync(int id) =>
        api.DeleteAsync($"cars/{id}");
}
