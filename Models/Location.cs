using System.Text.Json.Serialization;

namespace DriveNow.Models;

public class Location
{
    public int Id { get; set; }

    [JsonPropertyName("branchName")]
    public string Name { get; set; } = "";

    public string City { get; set; } = "";

    public string County { get; set; } = "";

    public string Address { get; set; } = "";

    public string Phone { get; set; } = "";
}
