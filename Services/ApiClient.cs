using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DriveNow.Services;

public class ApiClient(HttpClient httpClient)
{
    public async Task<T> GetAsync<T>(string endpoint) where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        using var response = await SendAsync(request);

        try
        {
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new ApiException("The API returned no data. Please refresh.");
        }
        catch (JsonException)
        {
            throw new ApiException(
                "The API returned an unexpected data format. Please try again later.");
        }
    }

    public async Task SendJsonAsync<T>(
        HttpMethod method,
        string endpoint,
        T data)
    {
        using var request = new HttpRequestMessage(method, endpoint)
        {
            Content = JsonContent.Create(data)
        };

        using var response = await SendAsync(request);
    }

    public async Task DeleteAsync(string endpoint)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, endpoint);
        using var response = await SendAsync(request);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request)
    {
        try
        {
            var response = await httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
                return response;

            var statusCode = response.StatusCode;

            var message = statusCode switch
            {
                HttpStatusCode.BadRequest =>
                    "The API rejected these values. Check the form and try again.",

                HttpStatusCode.NotFound =>
                    "The requested record could not be found. Refresh the list.",

                HttpStatusCode.Conflict =>
                    "This request conflicts with an existing registration or booking.",

                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                    "The rental API refused access to this request.",

                _ =>
                    "The rental API is unavailable. Please try again later."
            };

            response.Dispose();

            throw new ApiException(message, statusCode);
        }
        catch (HttpRequestException)
        {
            throw new ApiException(
                "Cannot reach the rental API. Check your connection and try again.");
        }
        catch (TaskCanceledException)
        {
            throw new ApiException(
                "The rental API took too long to respond. Please try again.");
        }
    }
}
